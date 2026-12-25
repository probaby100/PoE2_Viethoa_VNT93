using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace PoE2VietHoa
{
    public sealed class P2sfGlyphRecord
    {
        public int Id;
        public float X;
        public float Y;
        public float Width;
        public float Height;
        public float XOffset;
        public float YOffset;
        public float XAdvance;
        public float Scale;
    }

    public sealed class P2sfKerningRecord
    {
        public int Left;
        public int Right;
        public float XAdvanceOffset;
    }

    public sealed class P2sfFaceInfoData
    {
        public string Name;
        public float PointSize;
        public float Scale;
        public int CharacterCount;
        public float LineHeight;
        public float Baseline;
        public float Ascender;
        public float CapHeight;
        public float Descender;
        public float CenterLine;
        public float SuperscriptOffset;
        public float SubscriptOffset;
        public float SubSize;
        public float Underline;
        public float UnderlineThickness;
        public float TabWidth;
        public float Padding;
        public float AtlasWidth;
        public float AtlasHeight;
    }

    /// <summary>
    /// Pure-.NET decoded representation of a P2SF v1 pre-baked TMP SDF file (*.tmpsdf).
    /// Separated from UnityEngine object instantiation so offline C# verification harnesses
    /// can validate 100% of .tmpsdf files outside Unity.
    /// </summary>
    public sealed class P2sfFontData
    {
        public string SourceFilePath;
        public uint PayloadCrc32;
        public uint UncompressedLength;

        public string FontAssetName;
        public string PackId;
        public int VanillaAssetPathId;
        public int VanillaAtlasPathId;
        public bool KeepLigatures;
        public bool IsIlluminated;
        public int LnumsStartAt;
        public float GradientScale;
        public float WeightNormal;
        public float WeightBold;
        public float OpticalScale;

        public P2sfFaceInfoData FaceInfo;

        public float NormalStyle;
        public float NormalSpacingOffset;
        public float BoldStyle;
        public float BoldSpacing;
        public byte ItalicStyle;
        public byte TabSize;

        public string Weight4ItalicName;
        public string Weight7RegularName;
        public string Weight7ItalicName;

        public P2sfGlyphRecord[] Glyphs;
        public P2sfKerningRecord[] KerningPairs;

        public int AtlasWidth;
        public int AtlasHeight;
        public byte[] AtlasRaw;
    }

    /// <summary>
    /// Decodes P2SF v1 binary files and instantiates runtime TMPro.TMP_FontAsset clones
    /// strictly obeying 02_fonts/font_pack_contract.json.
    /// </summary>
    public static class TmpSdfFontLoader
    {
        private const uint ExpectedVersion = 1u;

        // Cached private FieldInfos on TMPro.TMP_FontAsset (verified via reflection against Assembly-CSharp.dll)
        private static readonly FieldInfo s_LnumsStartAtField =
            AccessTools.Field(typeof(TMP_FontAsset), "m_lnumsStartAt");
        private static readonly FieldInfo s_IsIlluminatedField =
            AccessTools.Field(typeof(TMP_FontAsset), "m_isIlluminated");
        private static readonly FieldInfo s_LigaturesField =
            AccessTools.Field(typeof(TMP_FontAsset), "m_ligatures");

        /// <summary>
        /// Pure-.NET parser for P2SF v1 files (*.tmpsdf). Verifies magic, version, flags,
        /// uncompressed length, IEEE CRC32, and exact EOF consumption.
        /// </summary>
        public static P2sfFontData ParseP2sfFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                throw new FileNotFoundException("P2SF font file not found: " + path, path);
            }

            byte[] raw = File.ReadAllBytes(path);
            if (raw.Length < 20)
            {
                throw new InvalidDataException("P2SF file too small (" + raw.Length + " bytes): " + path);
            }
            if (raw[0] != (byte)'P' || raw[1] != (byte)'2' ||
                raw[2] != (byte)'S' || raw[3] != (byte)'F')
            {
                throw new InvalidDataException("Invalid P2SF magic header in " + path);
            }

            uint version = BitConverter.ToUInt32(raw, 4);
            uint flags = BitConverter.ToUInt32(raw, 8);
            uint expectedCrc = BitConverter.ToUInt32(raw, 12);
            uint expectedUncomp = BitConverter.ToUInt32(raw, 16);

            if (version != ExpectedVersion)
            {
                throw new InvalidDataException("Unsupported P2SF version " + version + " in " + path);
            }
            if (flags != 0u)
            {
                throw new InvalidDataException("Unexpected P2SF flags " + flags + " in " + path);
            }
            if (expectedUncomp == 0u || expectedUncomp > 32u * 1024u * 1024u)
            {
                throw new InvalidDataException("Invalid P2SF expectedUncomp " + expectedUncomp + " in " + path);
            }

            // Zero-copy LOH GZip decompression: allocate exact payload buffer ONCE instead of
            // MemoryStream + outMs.ToArray() (eliminates ~43 MB of duplicate LOH buffers per pack!).
            byte[] payload = new byte[(int)expectedUncomp];
            using (MemoryStream compMs = new MemoryStream(raw, 20, raw.Length - 20))
            using (GZipStream gz = new GZipStream(compMs, CompressionMode.Decompress))
            {
                int totalRead = 0;
                while (totalRead < payload.Length)
                {
                    int read = gz.Read(payload, totalRead, payload.Length - totalRead);
                    if (read <= 0)
                    {
                        break;
                    }
                    totalRead += read;
                }
                if ((uint)totalRead != expectedUncomp || gz.ReadByte() != -1)
                {
                    throw new InvalidDataException(string.Format(
                        "P2SF uncompressed length mismatch in {0}: expected {1}, got {2}.",
                        path, expectedUncomp, totalRead));
                }
            }

            uint actualCrc = TranslationStore.ComputeCrc32(payload);
            if (actualCrc != expectedCrc)
            {
                throw new InvalidDataException(string.Format(
                    "P2SF CRC32 mismatch in {0}: expected 0x{1:X8}, got 0x{2:X8}.",
                    path, expectedCrc, actualCrc));
            }

            P2sfFontData data = new P2sfFontData();
            data.SourceFilePath = path;
            data.PayloadCrc32 = actualCrc;
            data.UncompressedLength = expectedUncomp;

            using (MemoryStream ms = new MemoryStream(payload, false))
            using (BinaryReader br = new BinaryReader(ms, Encoding.UTF8))
            {
                data.FontAssetName = ReadU16Utf8(br);
                data.PackId = ReadU16Utf8(br);
                data.VanillaAssetPathId = br.ReadInt32();
                data.VanillaAtlasPathId = br.ReadInt32();

                data.KeepLigatures = br.ReadByte() != 0;
                data.IsIlluminated = br.ReadByte() != 0;
                br.ReadByte(); // reserved[0]
                br.ReadByte(); // reserved[1]

                data.LnumsStartAt = br.ReadInt32();
                data.GradientScale = br.ReadSingle();
                data.WeightNormal = br.ReadSingle();
                data.WeightBold = br.ReadSingle();
                data.OpticalScale = br.ReadSingle();

                P2sfFaceInfoData fi = new P2sfFaceInfoData();
                fi.Name = ReadU16Utf8(br);
                fi.PointSize = br.ReadSingle();
                fi.Scale = br.ReadSingle();
                fi.CharacterCount = br.ReadInt32();
                fi.LineHeight = br.ReadSingle();
                fi.Baseline = br.ReadSingle();
                fi.Ascender = br.ReadSingle();
                fi.CapHeight = br.ReadSingle();
                fi.Descender = br.ReadSingle();
                fi.CenterLine = br.ReadSingle();
                fi.SuperscriptOffset = br.ReadSingle();
                fi.SubscriptOffset = br.ReadSingle();
                fi.SubSize = br.ReadSingle();
                fi.Underline = br.ReadSingle();
                fi.UnderlineThickness = br.ReadSingle();
                fi.TabWidth = br.ReadSingle();
                fi.Padding = br.ReadSingle();
                fi.AtlasWidth = br.ReadSingle();
                fi.AtlasHeight = br.ReadSingle();
                data.FaceInfo = fi;

                data.NormalStyle = br.ReadSingle();
                data.NormalSpacingOffset = br.ReadSingle();
                data.BoldStyle = br.ReadSingle();
                data.BoldSpacing = br.ReadSingle();
                data.ItalicStyle = br.ReadByte();
                data.TabSize = br.ReadByte();
                br.ReadUInt16(); // pad

                data.Weight4ItalicName = ReadU16Utf8(br);
                data.Weight7RegularName = ReadU16Utf8(br);
                data.Weight7ItalicName = ReadU16Utf8(br);

                int glyphCount = br.ReadInt32();
                if (glyphCount < 0 || glyphCount > 65536)
                {
                    throw new InvalidDataException("Invalid glyphCount " + glyphCount + " in " + path);
                }
                P2sfGlyphRecord[] glyphs = new P2sfGlyphRecord[glyphCount];
                for (int i = 0; i < glyphCount; i++)
                {
                    P2sfGlyphRecord g = new P2sfGlyphRecord();
                    g.Id = br.ReadInt32();
                    g.X = br.ReadSingle();
                    g.Y = br.ReadSingle();
                    g.Width = br.ReadSingle();
                    g.Height = br.ReadSingle();
                    g.XOffset = br.ReadSingle();
                    g.YOffset = br.ReadSingle();
                    g.XAdvance = br.ReadSingle();
                    g.Scale = br.ReadSingle();
                    glyphs[i] = g;
                }
                data.Glyphs = glyphs;

                int kernCount = br.ReadInt32();
                if (kernCount < 0 || kernCount > 262144)
                {
                    throw new InvalidDataException("Invalid kernCount " + kernCount + " in " + path);
                }
                P2sfKerningRecord[] kerns = new P2sfKerningRecord[kernCount];
                for (int i = 0; i < kernCount; i++)
                {
                    P2sfKerningRecord k = new P2sfKerningRecord();
                    k.Left = br.ReadInt32();
                    k.Right = br.ReadInt32();
                    k.XAdvanceOffset = br.ReadSingle();
                    kerns[i] = k;
                }
                data.KerningPairs = kerns;

                data.AtlasWidth = br.ReadInt32();
                data.AtlasHeight = br.ReadInt32();
                int rawLen = br.ReadInt32();
                int expectedAtlasBytes = data.AtlasWidth * data.AtlasHeight;
                if (data.AtlasWidth <= 0 || data.AtlasHeight <= 0 || rawLen != expectedAtlasBytes)
                {
                    throw new InvalidDataException(string.Format(
                        "Invalid atlas dimensions/length in {0}: {1}x{2} rawLen={3}.",
                        path, data.AtlasWidth, data.AtlasHeight, rawLen));
                }
                byte[] atlasRaw = br.ReadBytes(rawLen);
                if (atlasRaw.Length != rawLen)
                {
                    throw new EndOfStreamException("Unexpected EOF reading atlas bytes in " + path);
                }
                data.AtlasRaw = atlasRaw;

                if (ms.Position != payload.Length)
                {
                    throw new InvalidDataException(string.Format(
                        "P2SF trailing bytes in {0}: parsed {1} != {2}.",
                        path, ms.Position, payload.Length));
                }
            }

            return data;
        }

        /// <summary>
        /// Instantiates a live TMPro.TMP_FontAsset clone from decoded P2SF data and a vanilla
        /// template TMP_FontAsset, never mutating the vanilla asset, material, texture, or fontWeights array.
        /// Follows font_pack_contract.json steps 2..8 verbatim.
        /// </summary>
        public static TMP_FontAsset InstantiateFromVanilla(
            P2sfFontData data,
            TMP_FontAsset vanillaFont,
            HashSet<int> trackedOurMaterialIds)
        {
            if (data == null || vanillaFont == null)
            {
                return null;
            }

            // Step 2: Create Alpha8 SDF atlas Texture2D (raw bytes are already Unity bottom-up)
            Texture2D tex = new Texture2D(data.AtlasWidth, data.AtlasHeight, TextureFormat.Alpha8, false);
            tex.name = data.FontAssetName + " [" + data.PackId + "] Atlas";
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.anisoLevel = 1;
            tex.LoadRawTextureData(data.AtlasRaw);
            tex.Apply(false, true);
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;

            // Step 3: Ensure ShaderUtilities property IDs are initialized, then clone default Material
            // CRITICAL: derive material name from data.FontAssetName (NEVER vanillaFont.material.name),
            // preventing materialHashCode collision between EspinosaNova-Logo SDF & Regular SDF!
            if (!ShaderUtilities.isInitialized)
            {
                ShaderUtilities.GetShaderPropertyIDs();
            }

            Material mat = new Material(vanillaFont.material);
            mat.name = data.FontAssetName + " [" + data.PackId + "] Material";
            mat.hideFlags = HideFlags.DontUnloadUnusedAsset;

            mat.SetTexture(ShaderUtilities.ID_MainTex, tex);
            if (mat.HasProperty(ShaderUtilities.ID_TextureWidth))
            {
                mat.SetFloat(ShaderUtilities.ID_TextureWidth, (float)data.AtlasWidth);
            }
            if (mat.HasProperty(ShaderUtilities.ID_TextureHeight))
            {
                mat.SetFloat(ShaderUtilities.ID_TextureHeight, (float)data.AtlasHeight);
            }
            if (mat.HasProperty(ShaderUtilities.ID_GradientScale))
            {
                mat.SetFloat(ShaderUtilities.ID_GradientScale, data.GradientScale);
            }
            if (mat.HasProperty(ShaderUtilities.ID_WeightNormal))
            {
                mat.SetFloat(ShaderUtilities.ID_WeightNormal, data.WeightNormal);
            }
            if (mat.HasProperty(ShaderUtilities.ID_WeightBold))
            {
                mat.SetFloat(ShaderUtilities.ID_WeightBold, data.WeightBold);
            }
            ShaderUtilities.UpdateShaderRatios(mat);

            if (trackedOurMaterialIds != null)
            {
                trackedOurMaterialIds.Add(mat.GetInstanceID());
            }

            // Step 4: Clone TMP_FontAsset (never mutate vanillaFont!)
            TMP_FontAsset clone = UnityEngine.Object.Instantiate(vanillaFont);
            clone.name = data.FontAssetName + " [" + data.PackId + "]";
            clone.hideFlags = HideFlags.DontUnloadUnusedAsset;
            clone.atlas = tex;
            clone.material = mat;

            // Clone fallback list defensively so vanilla fallbackFontAssets is never mutated
            if (vanillaFont.fallbackFontAssets != null)
            {
                clone.fallbackFontAssets = new List<TMP_FontAsset>(vanillaFont.fallbackFontAssets);
            }

            // Step 5: Populate FaceInfo, TMP_Glyph[], and non-null KerningTable
            FaceInfo fi = new FaceInfo();
            fi.Name = data.FaceInfo.Name;
            fi.PointSize = data.FaceInfo.PointSize;
            fi.Scale = data.FaceInfo.Scale;
            fi.CharacterCount = data.FaceInfo.CharacterCount;
            fi.LineHeight = data.FaceInfo.LineHeight;
            fi.Baseline = data.FaceInfo.Baseline;
            fi.Ascender = data.FaceInfo.Ascender;
            fi.CapHeight = data.FaceInfo.CapHeight;
            fi.Descender = data.FaceInfo.Descender;
            fi.CenterLine = data.FaceInfo.CenterLine;
            fi.SuperscriptOffset = data.FaceInfo.SuperscriptOffset;
            fi.SubscriptOffset = data.FaceInfo.SubscriptOffset;
            fi.SubSize = data.FaceInfo.SubSize;
            fi.Underline = data.FaceInfo.Underline;
            fi.UnderlineThickness = data.FaceInfo.UnderlineThickness;
            fi.TabWidth = data.FaceInfo.TabWidth;
            fi.Padding = data.FaceInfo.Padding;
            fi.AtlasWidth = data.FaceInfo.AtlasWidth;
            fi.AtlasHeight = data.FaceInfo.AtlasHeight;
            clone.AddFaceInfo(fi);

            TMP_Glyph[] glyphArr = new TMP_Glyph[data.Glyphs.Length];
            for (int i = 0; i < data.Glyphs.Length; i++)
            {
                P2sfGlyphRecord src = data.Glyphs[i];
                TMP_Glyph g = new TMP_Glyph();
                g.id = src.Id;
                g.x = src.X;
                g.y = src.Y;
                g.width = src.Width;
                g.height = src.Height;
                g.xOffset = src.XOffset;
                g.yOffset = src.YOffset;
                g.xAdvance = src.XAdvance;
                g.scale = src.Scale;
                glyphArr[i] = g;
            }
            clone.AddGlyphInfo(glyphArr);

            KerningTable kt = new KerningTable();
            List<KerningPair> pairs = new List<KerningPair>(data.KerningPairs.Length);
            for (int i = 0; i < data.KerningPairs.Length; i++)
            {
                P2sfKerningRecord kr = data.KerningPairs[i];
                pairs.Add(new KerningPair(kr.Left, kr.Right, kr.XAdvanceOffset));
            }
            kt.kerningPairs = pairs; // Guaranteed non-null even when count == 0
            clone.AddKerningInfo(kt);

            // Step 6: Set 3 private fields via cached FieldInfo
            if (s_LnumsStartAtField != null)
            {
                s_LnumsStartAtField.SetValue(clone, data.LnumsStartAt);
            }
            if (s_IsIlluminatedField != null)
            {
                s_IsIlluminatedField.SetValue(clone, data.IsIlluminated);
            }
            if (s_LigaturesField != null)
            {
                s_LigaturesField.SetValue(clone, data.KeepLigatures ? vanillaFont.Ligatures : null);
            }

            // Step 7: Style fields + defensive clone of fontWeights array (linked in pack pass)
            clone.normalStyle = data.NormalStyle;
            clone.normalSpacingOffset = data.NormalSpacingOffset;
            clone.boldStyle = data.BoldStyle;
            clone.boldSpacing = data.BoldSpacing;
            clone.italicStyle = data.ItalicStyle;
            clone.tabSize = data.TabSize;

            if (vanillaFont.fontWeights != null)
            {
                clone.fontWeights = (TMP_FontWeights[])vanillaFont.fontWeights.Clone();
            }

            // Step 8: Rebuild characterDictionary, kerningDictionary, hashCode, materialHashCode
            clone.ReadFontDefinition();
            return clone;
        }

        /// <summary>
        /// Releases heavy temporary arrays (~4.2 MB AtlasRaw + glyph/kerning arrays per face) once
        /// the live TMP_FontAsset and GPU Texture2D have been instantiated, saving ~45-90 MB of RAM
        /// on 8 GB systems while retaining lightweight scalar metadata (GradientScale, weight names).
        /// </summary>
        public static void ReleaseHeavyPayloadBuffers(P2sfFontData data)
        {
            if (data == null)
            {
                return;
            }
            data.AtlasRaw = null;
            data.Glyphs = null;
            data.KerningPairs = null;
        }

        private static string ReadU16Utf8(BinaryReader br)
        {
            ushort len = br.ReadUInt16();
            if (len == 0)
            {
                return string.Empty;
            }
            byte[] bytes = br.ReadBytes(len);
            if (bytes.Length != len)
            {
                throw new EndOfStreamException("Unexpected EOF reading u16 UTF-8 string in P2SF.");
            }
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
