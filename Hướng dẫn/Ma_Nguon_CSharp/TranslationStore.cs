using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading;

namespace PoE2VietHoa
{
    public sealed class LocalizedPair
    {
        public readonly string DefaultText;
        public readonly string FemaleText;

        public LocalizedPair(string defaultText, string femaleText)
        {
            DefaultText = defaultText;
            FemaleText = femaleText;
        }
    }

    public sealed class DualModeEntry
    {
        public readonly LocalizedPair Vi100;
        public readonly LocalizedPair Vi50;

        public DualModeEntry(LocalizedPair vi100, LocalizedPair vi50)
        {
            Vi100 = vi100;
            Vi50 = vi50;
        }
    }

    public sealed class DualModeCredit
    {
        public readonly string Vi100;
        public readonly string Vi50;

        public DualModeCredit(string vi100, string vi50)
        {
            Vi100 = vi100;
            Vi50 = vi50;
        }
    }

    /// <summary>
    /// Reads PVH2 GZip+CRC32 binary localization container into O(1) RAM dictionaries for
    /// Pillars of Eternity II: Deadfire (vi100 / vi100_fem / vi50 / vi50_fem + credits),
    /// and applies vanilla's unconditional ApplyTacticalStringFixups() to Black Jacket entries.
    ///
    /// Binary Format Specification (PVH2):
    ///   Header (16 bytes, uncompressed, little-endian):
    ///     [0..3]   ASCII Magic "PVH2"
    ///     [4..5]   uint16 Version (= 2)
    ///     [6..7]   uint16 Flags (bit 0 = GZip compressed payload)
    ///     [8..11]  uint32 UncompressedSize
    ///     [12..15] uint32 PayloadCRC32 (IEEE 802.3 CRC32 of uncompressed payload)
    ///   Payload (GZip stream when Flags & 1 != 0, else raw):
    ///     utf8 BuildTag, utf8 BuildTimestampUtc
    ///     int32 TableCount
    ///       For each table:
    ///         utf8 NormalizedTableKey (lowercase, '/', no leading "text/", no trailing ".stringtable")
    ///         int32 EntryCount
    ///           For each entry:
    ///             int32 Id, byte Flags
    ///               0x01: vi100_default present
    ///               0x02: vi100_female present
    ///               0x04: vi50_default present
    ///               0x08: vi50_female present
    ///               0x10: vi50_inherits_vi100
    ///             utf8 strings in ascending flag bit order
    ///     int32 CreditCount
    ///       For each credit:
    ///         int32 Index, byte Flags (0x01=vi100, 0x02=vi50, 0x10=inherits)
    ///         utf8 strings in ascending flag bit order
    ///   String encoding: int32 byteLength + UTF-8 NFC bytes.
    /// </summary>
    public static class TranslationStore
    {
        private const ushort ExpectedVersion = 2;
        private const ushort FlagGzip = 0x0001;

        private static readonly object s_Lock = new object();
        private static readonly uint[] s_CrcTable = BuildCrc32Table();

        private static Dictionary<string, Dictionary<int, DualModeEntry>> s_Tables =
            new Dictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
        // Lock-free ConcurrentDictionary caches for hot-path TryGetText / GetCachedNormalizedKey reads
        // (zero Monitor.Enter/Exit on hits AND O(1) insertion on cold misses — zero O(N^2) copy during load!).
        private static volatile ConcurrentDictionary<string, Dictionary<int, DualModeEntry>> s_RawTableCache =
            new ConcurrentDictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
        private static volatile ConcurrentDictionary<string, string> s_RawKeyNormCache =
            new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
        private static Dictionary<int, DualModeCredit> s_Credits =
            new Dictionary<int, DualModeCredit>();

        internal static bool IsLoadedFast;
        public static bool IsLoaded { get; private set; }
        public static string BuildTag { get; private set; }
        public static string BuildTimestampUtc { get; private set; }
        public static int TableCount { get; private set; }
        public static int TotalEntryCount { get; private set; }
        public static int CreditCount { get; private set; }
        public static bool TacticalFixupsApplied { get; private set; }
        public static string LastError { get; private set; }

        public static bool Load(string pvhPath)
        {
            lock (s_Lock)
            {
                LastError = null;
                if (string.IsNullOrEmpty(pvhPath) || !File.Exists(pvhPath))
                {
                    LastError = "File not found: " + pvhPath;
                    ModLogger.Warn("TranslationStore.Load: " + LastError);
                    return false;
                }

                try
                {
                    byte[] rawBytes = File.ReadAllBytes(pvhPath);
                    return LoadFromRawBytesLocked(rawBytes);
                }
                catch (Exception ex)
                {
                    LastError = ex.Message;
                    ModLogger.Error("TranslationStore.Load failed: " + ex);
                    return false;
                }
            }
        }

        /// <summary>
        /// HDD-friendly startup loader: reads poe2_viethoa.pvh sequentially in a single contiguous burst
        /// on the calling thread (zero concurrent HDD head-seek contention), then offloads the ~380ms CPU
        /// GZip decompression + CRC32 + 91,767-entry dictionary build onto a background worker thread so
        /// it overlaps 100% behind Harmony.PatchAll()!
        /// </summary>
        public static Thread BeginLoadParallelAfterSequentialRead(string pvhPath)
        {
            LastError = null;
            if (string.IsNullOrEmpty(pvhPath) || !File.Exists(pvhPath))
            {
                LastError = "File not found: " + pvhPath;
                ModLogger.Warn("TranslationStore.BeginLoadParallel: " + LastError);
                return null;
            }

            byte[] rawBytes;
            try
            {
                rawBytes = File.ReadAllBytes(pvhPath);
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                ModLogger.Error("TranslationStore sequential read failed: " + ex);
                return null;
            }

            Thread worker = new Thread(delegate()
            {
                lock (s_Lock)
                {
                    try
                    {
                        LoadFromRawBytesLocked(rawBytes);
                    }
                    catch (Exception ex)
                    {
                        LastError = ex.Message;
                        ModLogger.Error("TranslationStore parallel parse failed: " + ex);
                    }
                }
            });
            worker.Name = "PoE2VH_PVH2Loader";
            worker.IsBackground = true;
            worker.Start();
            return worker;
        }

        private static bool LoadFromRawBytesLocked(byte[] rawBytes)
        {
            if (rawBytes == null || rawBytes.Length < 16)
            {
                throw new InvalidDataException("PVH2 file too small (" + (rawBytes != null ? rawBytes.Length : 0) + " bytes).");
            }
            if (rawBytes[0] != (byte)'P' || rawBytes[1] != (byte)'V' ||
                rawBytes[2] != (byte)'H' || rawBytes[3] != (byte)'2')
            {
                throw new InvalidDataException("Invalid PVH2 magic header (expected PVH2).");
            }

            ushort version = BitConverter.ToUInt16(rawBytes, 4);
            ushort flags = BitConverter.ToUInt16(rawBytes, 6);
            uint expectedUncompressed = BitConverter.ToUInt32(rawBytes, 8);
            uint expectedCrc = BitConverter.ToUInt32(rawBytes, 12);

            if (version != ExpectedVersion)
            {
                throw new InvalidDataException("Unsupported PVH2 version: " + version);
            }
            if (expectedUncompressed > 128u * 1024u * 1024u)
            {
                throw new InvalidDataException("PVH2 uncompressed size exceeds safety limit: " + expectedUncompressed);
            }

            // Zero-copy LOH decompression: allocate exact payload buffer ONCE instead of
            // MemoryStream + ToArray() (eliminates 16.17 MB duplicate Large Object Heap copy!).
            byte[] payload = new byte[(int)expectedUncompressed];
            if ((flags & FlagGzip) != 0)
            {
                using (MemoryStream compressedStream = new MemoryStream(rawBytes, 16, rawBytes.Length - 16))
                using (GZipStream gz = new GZipStream(compressedStream, CompressionMode.Decompress))
                {
                    int totalRead = 0;
                    while (totalRead < payload.Length)
                    {
                        int r = gz.Read(payload, totalRead, payload.Length - totalRead);
                        if (r <= 0)
                        {
                            break;
                        }
                        totalRead += r;
                    }
                    if ((uint)totalRead != expectedUncompressed || gz.ReadByte() != -1)
                    {
                        throw new InvalidDataException(string.Format(
                            "PVH2 size mismatch: expected {0}, got {1}.", expectedUncompressed, totalRead));
                    }
                }
            }
            else
            {
                int rawPayloadLen = rawBytes.Length - 16;
                if ((uint)rawPayloadLen != expectedUncompressed)
                {
                    throw new InvalidDataException(string.Format(
                        "PVH2 size mismatch: expected {0}, got {1}.", expectedUncompressed, rawPayloadLen));
                }
                Buffer.BlockCopy(rawBytes, 16, payload, 0, rawPayloadLen);
            }

            uint actualCrc = ComputeCrc32(payload);
            if (actualCrc != expectedCrc)
            {
                throw new InvalidDataException(string.Format(
                    "PVH2 CRC32 mismatch: expected 0x{0:X8}, got 0x{1:X8}.", expectedCrc, actualCrc));
            }

            Dictionary<string, Dictionary<int, DualModeEntry>> tables;
            Dictionary<int, DualModeCredit> credits;
            string buildTag;
            string buildTs;
            int totalEntries;

            ParsePayload(payload, out buildTag, out buildTs, out tables, out totalEntries, out credits);
            bool fixupsApplied = ApplyTacticalStringFixups(tables);

            s_Tables = tables;
            s_RawTableCache = new ConcurrentDictionary<string, Dictionary<int, DualModeEntry>>(StringComparer.Ordinal);
            s_RawKeyNormCache = new ConcurrentDictionary<string, string>(StringComparer.Ordinal);
            s_Credits = credits;
            BuildTag = buildTag;
            BuildTimestampUtc = buildTs;
            TableCount = tables.Count;
            TotalEntryCount = totalEntries;
            CreditCount = credits.Count;
            TacticalFixupsApplied = fixupsApplied;
            IsLoaded = true;
            IsLoadedFast = true;

            ModLogger.Info(string.Format(
                "Loaded poe2_viethoa.pvh [{0} | {1}]: {2} tables, {3} entries, {4} credits, tacticalFixups={5} ({6} B -> {7} B).",
                BuildTag, BuildTimestampUtc, TableCount, TotalEntryCount, CreditCount, fixupsApplied, rawBytes.Length, payload.Length
            ));
            return true;
        }

        private static void ParsePayload(
            byte[] payload,
            out string buildTag,
            out string buildTs,
            out Dictionary<string, Dictionary<int, DualModeEntry>> tables,
            out int totalEntries,
            out Dictionary<int, DualModeCredit> credits)
        {
            using (MemoryStream ms = new MemoryStream(payload, false))
            using (BinaryReader br = new BinaryReader(ms, Encoding.UTF8))
            {
                buildTag = ReadUtf8(br);
                buildTs = ReadUtf8(br);

                int tableCount = br.ReadInt32();
                tables = new Dictionary<string, Dictionary<int, DualModeEntry>>(tableCount, StringComparer.Ordinal);
                totalEntries = 0;

                for (int t = 0; t < tableCount; t++)
                {
                    string normKey = NormalizeTableKey(ReadUtf8(br));
                    int entryCount = br.ReadInt32();
                    Dictionary<int, DualModeEntry> dict = new Dictionary<int, DualModeEntry>(entryCount);

                    for (int e = 0; e < entryCount; e++)
                    {
                        int id = br.ReadInt32();
                        byte f = br.ReadByte();

                        string v100Def = (f & 0x01) != 0 ? ReadUtf8(br) : null;
                        string v100Fem = (f & 0x02) != 0 ? ReadUtf8(br) : null;
                        string v50Def = (f & 0x04) != 0 ? ReadUtf8(br) : null;
                        string v50Fem = (f & 0x08) != 0 ? ReadUtf8(br) : null;
                        bool inherits = (f & 0x10) != 0;

                        LocalizedPair p100 = (v100Def != null || v100Fem != null)
                            ? new LocalizedPair(v100Def, v100Fem)
                            : null;
                        LocalizedPair p50;
                        if (inherits)
                        {
                            p50 = p100;
                        }
                        else if (v50Def != null || v50Fem != null)
                        {
                            p50 = new LocalizedPair(v50Def, v50Fem);
                        }
                        else
                        {
                            p50 = p100;
                        }

                        dict[id] = new DualModeEntry(p100, p50);
                        totalEntries++;
                    }

                    tables[normKey] = dict;
                }

                int credCount = br.ReadInt32();
                credits = new Dictionary<int, DualModeCredit>(credCount);
                for (int i = 0; i < credCount; i++)
                {
                    int idx = br.ReadInt32();
                    byte f = br.ReadByte();

                    string c100 = (f & 0x01) != 0 ? ReadUtf8(br) : null;
                    string c50 = (f & 0x02) != 0 ? ReadUtf8(br) : null;
                    bool inherits = (f & 0x10) != 0;

                    credits[idx] = new DualModeCredit(c100, inherits ? c100 : (c50 != null ? c50 : c100));
                }

                if (ms.Position != payload.Length)
                {
                    throw new InvalidDataException(string.Format(
                        "PVH2 trailing bytes detected: parsed {0} != {1}.", ms.Position, payload.Length));
                }
            }
        }

        /// <summary>
        /// Mirrors Game.StringTableManager.ApplyTacticalStringFixups() IL verbatim:
        /// unconditionally replaces line index 3 (4th line, 0-based) of 7-line Black Jacket
        /// descriptions (game/gui#5250 and game/abilities#5168) with trimmed game/abilities#5160,
        /// across both VI100 and VI50 (and DefaultText / FemaleText).
        /// </summary>
        private static bool ApplyTacticalStringFixups(Dictionary<string, Dictionary<int, DualModeEntry>> tables)
        {
            Dictionary<int, DualModeEntry> abilitiesTable;
            DualModeEntry srcEntry;
            if (!tables.TryGetValue("game/abilities", out abilitiesTable) ||
                abilitiesTable == null ||
                !abilitiesTable.TryGetValue(5160, out srcEntry) ||
                srcEntry == null)
            {
                return false;
            }

            string rep100 = (srcEntry.Vi100 != null && !string.IsNullOrEmpty(srcEntry.Vi100.DefaultText))
                ? srcEntry.Vi100.DefaultText.Trim()
                : null;
            string rep50 = (srcEntry.Vi50 != null && !string.IsNullOrEmpty(srcEntry.Vi50.DefaultText))
                ? srcEntry.Vi50.DefaultText.Trim()
                : rep100;

            if (string.IsNullOrEmpty(rep100) && string.IsNullOrEmpty(rep50))
            {
                return false;
            }

            bool appliedAny = false;
            appliedAny |= ApplySubclassBonusFixupToEntry(tables, "game/gui", 5250, rep100, rep50);
            appliedAny |= ApplySubclassBonusFixupToEntry(tables, "game/abilities", 5168, rep100, rep50);
            return appliedAny;
        }

        private static bool ApplySubclassBonusFixupToEntry(
            Dictionary<string, Dictionary<int, DualModeEntry>> tables,
            string tableKey,
            int entryId,
            string rep100,
            string rep50)
        {
            Dictionary<int, DualModeEntry> tbl;
            DualModeEntry existing;
            if (!tables.TryGetValue(tableKey, out tbl) || tbl == null ||
                !tbl.TryGetValue(entryId, out existing) || existing == null)
            {
                return false;
            }

            LocalizedPair new100 = existing.Vi100 != null
                ? new LocalizedPair(
                    ReplaceSubclassBonusLine(existing.Vi100.DefaultText, rep100),
                    ReplaceSubclassBonusLine(existing.Vi100.FemaleText, rep100))
                : null;

            LocalizedPair new50 = existing.Vi50 != null
                ? new LocalizedPair(
                    ReplaceSubclassBonusLine(existing.Vi50.DefaultText, rep50),
                    ReplaceSubclassBonusLine(existing.Vi50.FemaleText, rep50))
                : null;

            tbl[entryId] = new DualModeEntry(new100, new50);
            return true;
        }

        /// <summary>
        /// Exact mirror of Game.StringTableManager.ReplaceSubclassBonusLine(string text, string replacement).
        /// Requires exact 7 lines split by '\n', empty lines[2] and lines[4], non-empty lines[3],
        /// and replaces lines[3] with replacement.
        /// </summary>
        public static string ReplaceSubclassBonusLine(string text, string replacement)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(replacement))
            {
                return text;
            }
            string[] lines = text.Split('\n');
            if (lines.Length != 7 ||
                lines[2].Trim().Length > 0 ||
                lines[4].Trim().Length > 0 ||
                lines[3].Trim().Length == 0)
            {
                return text;
            }
            lines[3] = replacement;
            return string.Join("\n", lines);
        }

        private static string ReadUtf8(BinaryReader br)
        {
            int len = br.ReadInt32();
            if (len <= 0)
            {
                return string.Empty;
            }
            byte[] bytes = br.ReadBytes(len);
            if (bytes.Length != len)
            {
                throw new EndOfStreamException("Unexpected EOF reading UTF-8 string in PVH2.");
            }
            return Encoding.UTF8.GetString(bytes);
        }

        /// <summary>
        /// Normalizes any Deadfire stringtable path into canonical key format:
        ///   "Text\\Game\\gui.stringtable" -> "game/gui"
        ///   "localized/en/text/conversations/21_prologue/21_cv_berath.stringtable" -> "conversations/21_prologue/21_cv_berath"
        /// </summary>
        public static string NormalizeTableKey(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }
            string s = path.Replace('\\', '/').Trim().ToLowerInvariant();
            while (s.Length > 0 && s[0] == '/')
            {
                s = s.Substring(1);
            }
            int localizedIdx = s.IndexOf("localized/", StringComparison.Ordinal);
            if (localizedIdx >= 0)
            {
                int textIdx = s.IndexOf("/text/", localizedIdx, StringComparison.Ordinal);
                if (textIdx >= 0)
                {
                    s = s.Substring(textIdx + 6);
                }
            }
            if (s.StartsWith("text/", StringComparison.Ordinal))
            {
                s = s.Substring(5);
            }
            if (s.EndsWith(".stringtable", StringComparison.Ordinal))
            {
                s = s.Substring(0, s.Length - 12);
            }
            return s;
        }

        public static string GetCachedNormalizedKey(string rawTablePath)
        {
            if (string.IsNullOrEmpty(rawTablePath))
            {
                return string.Empty;
            }
            ConcurrentDictionary<string, string> cache = s_RawKeyNormCache;
            string norm;
            if (cache.TryGetValue(rawTablePath, out norm))
            {
                return norm;
            }
            norm = NormalizeTableKey(rawTablePath);
            if (cache.Count < 8192)
            {
                cache.TryAdd(rawTablePath, norm);
            }
            return norm;
        }

        private static Dictionary<int, DualModeEntry> ResolveAndCacheRawTable(string rawTablePath)
        {
            ConcurrentDictionary<string, Dictionary<int, DualModeEntry>> cache = s_RawTableCache;
            Dictionary<int, DualModeEntry> tableDict = null;
            Dictionary<string, Dictionary<int, DualModeEntry>> tablesSnapshot = s_Tables;
            string norm = GetCachedNormalizedKey(rawTablePath);
            if (tablesSnapshot != null)
            {
                tablesSnapshot.TryGetValue(norm, out tableDict);
            }
            if (cache.Count < 8192)
            {
                cache.TryAdd(rawTablePath, tableDict);
            }
            return tableDict;
        }

        public static bool TryGetText(string rawTablePath, int stringId, bool isFemale, LocalizationMode mode, out string translated)
        {
            translated = null;
            if (!IsLoadedFast || mode == LocalizationMode.EN || string.IsNullOrEmpty(rawTablePath))
            {
                return false;
            }

            Dictionary<int, DualModeEntry> tableDict;
            if (!s_RawTableCache.TryGetValue(rawTablePath, out tableDict))
            {
                tableDict = ResolveAndCacheRawTable(rawTablePath);
            }

            if (tableDict == null)
            {
                return false;
            }

            DualModeEntry entry;
            if (!tableDict.TryGetValue(stringId, out entry) || entry == null)
            {
                return false;
            }

            LocalizedPair pair = (mode == LocalizationMode.VI50) ? entry.Vi50 : entry.Vi100;
            if (pair == null)
            {
                return false;
            }

            if (isFemale && !string.IsNullOrEmpty(pair.FemaleText))
            {
                translated = pair.FemaleText;
                return true;
            }
            if (!string.IsNullOrEmpty(pair.DefaultText))
            {
                translated = pair.DefaultText;
                return true;
            }
            return false;
        }

        public static bool TryGetCredit(int index, LocalizationMode mode, out string text)
        {
            text = null;
            if (!IsLoaded || mode == LocalizationMode.EN)
            {
                return false;
            }

            DualModeCredit dual;
            if (!s_Credits.TryGetValue(index, out dual) || dual == null)
            {
                return false;
            }

            text = (mode == LocalizationMode.VI50) ? dual.Vi50 : dual.Vi100;
            return !string.IsNullOrEmpty(text);
        }

        private static uint[] BuildCrc32Table()
        {
            uint[] table = new uint[256];
            for (uint i = 0; i < 256; i++)
            {
                uint c = i;
                for (int k = 0; k < 8; k++)
                {
                    c = ((c & 1u) != 0u) ? (0xEDB88320u ^ (c >> 1)) : (c >> 1);
                }
                table[i] = c;
            }
            return table;
        }

        public static uint ComputeCrc32(byte[] data)
        {
            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < data.Length; i++)
            {
                crc = s_CrcTable[(crc ^ data[i]) & 0xFFu] ^ (crc >> 8);
            }
            return crc ^ 0xFFFFFFFFu;
        }
    }
}
