using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using Game;
using Game.UI;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace PoE2VietHoa
{
    public sealed class FontPackInfo
    {
        public string Id;
        public string DisplayName;
        public string Description;
        public string DirectoryPath;
        public bool IsLoaded;
        public int LoadedFaceCount;

        // Canonical face name -> decoded P2SF metadata & instantiated TMP_FontAsset clone
        public readonly Dictionary<string, P2sfFontData> DecodedFaces =
            new Dictionary<string, P2sfFontData>(StringComparer.Ordinal);
        public readonly Dictionary<string, TMP_FontAsset> ClonedFonts =
            new Dictionary<string, TMP_FontAsset>(StringComparer.Ordinal);
        // Pure-.NET set of faces already instantiated into GPU VRAM so background prefetch threads
        // never touch UnityEngine.Object references or re-read released AtlasRaw buffers.
        public readonly HashSet<string> InstantiatedFaceNames =
            new HashSet<string>(StringComparer.Ordinal);
        public bool PrefetchStarted;
    }

    internal sealed class TrackedTmpLabel
    {
        public WeakReference LabelRef;
        public TMP_FontAsset OriginalFont;
        public string CanonicalName;
        public Material OriginalPresetMaterial;
        public bool IsCustomPreset;
        public float OriginalFontSize;
        public float OriginalFontSizeMax;
        public bool HasDynamicFontSize;
    }

    internal sealed class TrackedCapitularPos
    {
        public WeakReference LabelRef;
        public Vector3 OriginalLocalPos;
    }

    internal struct PresetRestoreState
    {
        public Material DesiredPresetMaterial;
        public bool ApplyStandaloneScale;
        public float TargetFontSize;
        public float TargetFontSizeMax;
    }

    public static class FontManager
    {
        // Canonical 10 localized faces mapped to their exact P2SF filenames.
        // EspinosaNova-Ornaments SDF is intentionally excluded (NEVER touched!).
        private static readonly string[] s_CanonicalFaces = new string[]
        {
            "EspinosaNova-Regular SDF",
            "EspinosaNova-Bold SDF",
            "EspinosaNova-Italic SDF",
            "EspinosaNova-BoldItalic SDF",
            "EspinosaNova-Titling SDF",
            "EspinosaNova-CapitularIV SDF",
            "EspinosaNova-Logo SDF",
            "EspinosaNova-RotundaBoldAlt SDF",
            "BerkshireSwash-Regular SDF",
            "ARIAL SDF"
        };

        private static readonly Dictionary<string, string> s_FaceFileMap = BuildFaceFileMap();

        // Cached Reflection accessors (all verified against Assembly-CSharp.dll)
        private static readonly FieldInfo s_TmpFontAssetField =
            AccessTools.Field(typeof(TMP_Text), "m_fontAsset");
        private static readonly FieldInfo s_TmpSharedMaterialField =
            AccessTools.Field(typeof(TMP_Text), "m_sharedMaterial");
        private static readonly FieldInfo s_TmpPaddingField =
            AccessTools.Field(typeof(TMP_Text), "m_padding");
        private static readonly FieldInfo s_TmpParentPanelField =
            AccessTools.Field(typeof(TMP_Text), "m_parentPanel");
        private static readonly PropertyInfo s_TmpParentPanelProp =
            AccessTools.Property(typeof(TMP_Text), "ParentPanel");
        private static readonly FieldInfo s_TmpRendererField =
            AccessTools.Field(typeof(TextMeshPro), "m_renderer");
        private static readonly FieldInfo s_TmpMeshFilterField =
            AccessTools.Field(typeof(TextMeshPro), "m_meshFilter");
        private static readonly FieldInfo s_TmpIsMaskingEnabledField =
            AccessTools.Field(typeof(TextMeshPro), "m_isMaskingEnabled");
        private static readonly FieldInfo s_TmpIsAwakeField =
            AccessTools.Field(typeof(TMP_Text), "m_isAwake");
        private static readonly FieldInfo s_TmpMeshField =
            AccessTools.Field(typeof(TMP_Text), "m_mesh");
        private static readonly FieldInfo s_TmpUguiBaseMaterialField =
            AccessTools.Field(typeof(TextMeshProUGUI), "m_baseMaterial");
        private static readonly FieldInfo s_TmpUguiCanvasRendererField =
            AccessTools.Field(typeof(TextMeshProUGUI), "m_canvasRenderer");
        private static readonly FieldInfo s_TmpUguiCanvasField =
            AccessTools.Field(typeof(TextMeshProUGUI), "m_canvas");
        private static readonly MethodInfo s_TmpGetPaddingMethod =
            AccessTools.Method(typeof(TMP_Text), "GetPaddingForMaterial", Type.EmptyTypes);
        private static readonly FieldInfo s_UdfLabelField =
            AccessTools.Field(typeof(UIDynamicFontSize), "m_label");
        private static readonly FieldInfo s_PanelTmpMaterialsField =
            AccessTools.Field(typeof(UIPanel), "m_tmpMaterials");
        private static readonly MethodInfo s_PanelUpdateTmpMaterialsMethod =
            AccessTools.Method(typeof(UIPanel), "UpdateTMPMaterials", Type.EmptyTypes);
        private static readonly Type s_GeneratedMaterialType =
            AccessTools.Inner(typeof(UIPanel), "GeneratedMaterial");
        private static readonly FieldInfo s_GenMatOriginalField =
            s_GeneratedMaterialType != null ? AccessTools.Field(s_GeneratedMaterialType, "OriginalMaterial") : null;
        private static readonly FieldInfo s_GenMatNewField =
            s_GeneratedMaterialType != null ? AccessTools.Field(s_GeneratedMaterialType, "NewMaterial") : null;

        private static string s_FontsRootDir;
        private static readonly List<FontPackInfo> s_Packs = new List<FontPackInfo>();

        // Vanilla TMP_FontAsset templates keyed by canonical name (NEVER mutated!)
        private static readonly Dictionary<string, TMP_FontAsset> s_VanillaByCanonical =
            new Dictionary<string, TMP_FontAsset>(StringComparer.Ordinal);

        // Reverse map: our cloned TMP_FontAsset InstanceID -> canonical name
        private static readonly Dictionary<int, string> s_OurFontIdToCanonical =
            new Dictionary<int, string>();

        // All Material InstanceIDs created by us (default clones + preset clones)
        private static readonly HashSet<int> s_OurMaterialIds = new HashSet<int>();

        // Font Asset InstanceIDs intentionally ignored (e.g., EspinosaNova-Ornaments SDF)
        // so repeated checks never allocate font.name / NormalizeFontName() strings.
        private static readonly HashSet<int> s_IgnoredFontIds = new HashSet<int>();

        // Cached preset material clones keyed by packed ((long)origMatId << 32) | (uint)targetFontId
        // (zero boxing, zero string allocation!)
        private static readonly Dictionary<long, Material> s_SyncedPresetCache =
            new Dictionary<long, Material>();

        // Per-TMP_Text tracking keyed by component InstanceID
        private static readonly Dictionary<int, TrackedTmpLabel> s_TrackedLabels =
            new Dictionary<int, TrackedTmpLabel>();

        // Original prefab localPosition of UICapitularLabel.CapitalLabel keyed by InstanceID
        // so switching BeVietnamPro (!IsIlluminated) <-> EspinosaNova_VH / EN (IsIlluminated)
        // restores the exact vanilla woodcut-box offset verbatim.
        private static readonly Dictionary<int, TrackedCapitularPos> s_OriginalCapitularLocalPos =
            new Dictionary<int, TrackedCapitularPos>();

        // InstanceIDs of rogue UIAnchor components on UICapitularLabel.LowerLabel / LowerLabel2
        // (notably ScriptedInteraction's Capitular2 UIAnchor with runOnlyOnce=true & pixelOffset=(1.5,0))
        // that would otherwise snap the red inlay layer to a stale/bounds-shifted offset and self-destruct.
        private static readonly HashSet<int> s_SuppressedCapitularAnchorIds = new HashSet<int>();
        private static bool s_HasSuppressedCapitularAnchors;

        // Prevents double SyncCapitularLabel() execution when UICapitularLabel.set_text()
        // invokes RefreshLabels() internally.
        private static int s_CapitularSetTextDepth;

        // OverlayUI dynamic fonts loaded ONCE from BeVietnamPro/fonts.bundle (zero per-frame reload)
        private static bool s_OverlayBundleAttempted;
        private static AssetBundle s_OverlayBundle;
        private static Font s_OverlayRegularFont;
        private static Font s_OverlayBoldFont;

        private static bool s_InLiveApply;

        // Serializes .tmpsdf disk reads + GZip/CRC32 decode across the main thread and optional
        // idle-window background prefetch thread so mechanical/USB HDDs NEVER suffer concurrent
        // head-seek thrashing or duplicate file reads.
        private static readonly object s_DecodeLock = new object();

        public static IList<FontPackInfo> AvailablePacks
        {
            get { return s_Packs; }
        }

        private static Dictionary<string, string> BuildFaceFileMap()
        {
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.Ordinal);
            map["EspinosaNova-Regular SDF"] = "EspinosaNova-Regular_SDF.tmpsdf";
            map["EspinosaNova-Bold SDF"] = "EspinosaNova-Bold_SDF.tmpsdf";
            map["EspinosaNova-Italic SDF"] = "EspinosaNova-Italic_SDF.tmpsdf";
            map["EspinosaNova-BoldItalic SDF"] = "EspinosaNova-BoldItalic_SDF.tmpsdf";
            map["EspinosaNova-Titling SDF"] = "EspinosaNova-Titling_SDF.tmpsdf";
            map["EspinosaNova-CapitularIV SDF"] = "EspinosaNova-CapitularIV_SDF.tmpsdf";
            map["EspinosaNova-Logo SDF"] = "EspinosaNova-Logo_SDF.tmpsdf";
            map["EspinosaNova-RotundaBoldAlt SDF"] = "EspinosaNova-RotundaBoldAlt_SDF.tmpsdf";
            map["BerkshireSwash-Regular SDF"] = "BerkshireSwash-Regular_SDF.tmpsdf";
            map["ARIAL SDF"] = "ARIAL_SDF.tmpsdf";
            return map;
        }

        public static void Init(string fontsRootDir)
        {
            s_FontsRootDir = fontsRootDir;
            s_Packs.Clear();

            AddPackDescriptor(
                ConfigManager.PackIdEspinosa,
                "Espinosa Nova (Việt hóa)",
                "Phông gốc Pillars of Eternity II: Deadfire đã vá đủ 134/134 dấu tiếng Việt NFC, giữ nguyên mọi shader gốc & chữ mở đầu 2 màu CapitularIV, loại bỏ chữ ghép 'ch'.",
                Path.Combine(fontsRootDir, ConfigManager.PackIdEspinosa)
            );

            AddPackDescriptor(
                ConfigManager.PackIdBeVietnamPro,
                "Be Vietnam Pro",
                "Phông chữ không chân hiện đại thiết kế riêng cho tiếng Việt (SIL OFL 1.1), nướng sẵn atlas SDF 2048x2048 sắc nét, cân chỉnh tỷ lệ khớp hộp thoại Deadfire.",
                Path.Combine(fontsRootDir, ConfigManager.PackIdBeVietnamPro)
            );

            ModLogger.Info("FontManager initialized with " + s_Packs.Count + " pre-baked TMP SDF packs at " + fontsRootDir);
        }

        private static void AddPackDescriptor(string id, string displayName, string description, string dirPath)
        {
            FontPackInfo info = new FontPackInfo();
            info.Id = id;
            info.DisplayName = displayName;
            info.Description = description;
            info.DirectoryPath = dirPath;
            s_Packs.Add(info);
        }

        public static FontPackInfo GetPackById(string packId)
        {
            for (int i = 0; i < s_Packs.Count; i++)
            {
                if (string.Equals(s_Packs[i].Id, packId, StringComparison.OrdinalIgnoreCase))
                {
                    return s_Packs[i];
                }
            }
            return s_Packs.Count > 0 ? s_Packs[0] : null;
        }

        public static FontPackInfo GetActivePack()
        {
            return GetPackById(ConfigManager.Font);
        }

        /// <summary>
        /// Normalizes any TMP_FontAsset name (including "(Instance)", " [PackId]", or globalprefabs clones)
        /// into one of our 10 canonical face names. Returns null for EspinosaNova-Ornaments SDF or unknown faces.
        /// </summary>
        public static string NormalizeFontName(string rawName)
        {
            if (string.IsNullOrEmpty(rawName))
            {
                return null;
            }
            string s = rawName.Trim();

            int bracketIdx = s.IndexOf(" [", StringComparison.Ordinal);
            if (bracketIdx > 0)
            {
                s = s.Substring(0, bracketIdx).Trim();
            }
            if (s.EndsWith(" (Instance)", StringComparison.Ordinal))
            {
                s = s.Substring(0, s.Length - 11).Trim();
            }

            // Explicitly leave EspinosaNova-Ornaments SDF untouched
            if (string.Equals(s, "EspinosaNova-Ornaments SDF", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (s_FaceFileMap.ContainsKey(s))
            {
                return s;
            }

            // Case-insensitive fallback match across our 10 canonical faces
            for (int i = 0; i < s_CanonicalFaces.Length; i++)
            {
                if (string.Equals(s, s_CanonicalFaces[i], StringComparison.OrdinalIgnoreCase))
                {
                    return s_CanonicalFaces[i];
                }
            }

            return null;
        }

        /// <summary>
        /// Discovers and caches read-only references to vanilla TMP_FontAsset templates from
        /// UIDynamicFontManager and loaded Unity resources without mutating any vanilla field.
        /// </summary>
        public static void DiscoverVanillaFonts()
        {
            DiscoverVanillaFonts(true);
        }

        public static void DiscoverVanillaFonts(bool allowFullScan)
        {
            try
            {
                UIDynamicFontManager mgr = UIDynamicFontManager.Instance;
                if (mgr != null)
                {
                    RegisterVanillaFont(mgr.TmpEspRegular);
                    RegisterVanillaFont(mgr.TmpEspTitling);
                    RegisterVanillaFont(mgr.TmpEspCapitularIV);
                    RegisterVanillaFont(mgr.TmpEspRotunda);
                    RegisterVanillaFont(mgr.TmpEspBoldItalic);
                    RegisterVanillaFont(mgr.TMPBerkshire);
                    RegisterVanillaFont(mgr.TmpArial);

                    if (mgr.TmpEspRegular != null && mgr.TmpEspRegular.fontWeights != null)
                    {
                        for (int i = 0; i < mgr.TmpEspRegular.fontWeights.Length; i++)
                        {
                            RegisterVanillaFont(mgr.TmpEspRegular.fontWeights[i].regularTypeface);
                            RegisterVanillaFont(mgr.TmpEspRegular.fontWeights[i].italicTypeface);
                        }
                    }
                }

                // Scan loaded TMP_FontAssets only when explicitly allowed (never inside tight GetVanillaFont misses
                // during synchronous scene loading!).
                if (allowFullScan && s_VanillaByCanonical.Count < s_CanonicalFaces.Length)
                {
                    TMP_FontAsset[] allFonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
                    for (int i = 0; i < allFonts.Length; i++)
                    {
                        RegisterVanillaFont(allFonts[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("DiscoverVanillaFonts warning: " + ex.Message);
            }
        }

        internal static void RegisterVanillaFont(TMP_FontAsset font)
        {
            if (font == null)
            {
                return;
            }
            if (s_OurFontIdToCanonical.ContainsKey(font.GetInstanceID()))
            {
                return;
            }
            string canonical = NormalizeFontName(font.name);
            if (string.IsNullOrEmpty(canonical))
            {
                return;
            }
            if (!s_VanillaByCanonical.ContainsKey(canonical) || s_VanillaByCanonical[canonical] == null)
            {
                s_VanillaByCanonical[canonical] = font;
            }
        }

        private static TMP_FontAsset GetVanillaFont(string canonicalName)
        {
            if (string.IsNullOrEmpty(canonicalName))
            {
                return null;
            }
            TMP_FontAsset vanilla;
            if (s_VanillaByCanonical.TryGetValue(canonicalName, out vanilla) && vanilla != null)
            {
                return vanilla;
            }
            DiscoverVanillaFonts(false);
            s_VanillaByCanonical.TryGetValue(canonicalName, out vanilla);
            return vanilla;
        }

        /// <summary>
        /// Sequentially pre-decodes all remaining .tmpsdf faces of the requested pack on a low-priority
        /// background thread (used during the idle 10s companyintro splash screen or when the user opens
        /// Ctrl+F10 / First-Run Picker) so HDD/USB users experience zero main-thread GZip/CRC32 stalls
        /// during MasterUI load and zero 1.5-3.0s HDD spin-up freezes mid-gameplay!
        /// </summary>
        public static void StartBackgroundPrefetch(string packId)
        {
            if (string.IsNullOrEmpty(packId))
            {
                return;
            }
            FontPackInfo pack = GetPackById(packId);
            if (pack == null)
            {
                return;
            }
            lock (s_DecodeLock)
            {
                if (pack.PrefetchStarted || pack.InstantiatedFaceNames.Count >= s_CanonicalFaces.Length)
                {
                    return;
                }
                pack.PrefetchStarted = true;
            }

            Thread worker = new Thread(delegate()
            {
                int prefetched = 0;
                for (int i = 0; i < s_CanonicalFaces.Length; i++)
                {
                    string face = s_CanonicalFaces[i];
                    try
                    {
                        lock (s_DecodeLock)
                        {
                            P2sfFontData existingData;
                            if (pack.InstantiatedFaceNames.Contains(face) ||
                                (pack.DecodedFaces.TryGetValue(face, out existingData) &&
                                 existingData != null && existingData.AtlasRaw != null))
                            {
                                continue;
                            }
                            string fileName;
                            if (!s_FaceFileMap.TryGetValue(face, out fileName))
                            {
                                continue;
                            }
                            string fullPath = Path.Combine(pack.DirectoryPath, fileName);
                            if (!File.Exists(fullPath))
                            {
                                continue;
                            }
                            pack.DecodedFaces[face] = TmpSdfFontLoader.ParseP2sfFile(fullPath);
                            prefetched++;
                        }
                    }
                    catch (Exception ex)
                    {
                        ModLogger.Warn("Background P2SF prefetch warning (" + pack.Id + "/" + face + "): " + ex.Message);
                    }
                }
                if (prefetched > 0)
                {
                    ModLogger.Info("Background P2SF prefetch ready [" + pack.Id + "]: " + prefetched + " face(s) pre-decoded into RAM.");
                }
            });
            worker.Name = "PoE2VH_FontPrefetch_" + pack.Id;
            worker.IsBackground = true;
            worker.Priority = System.Threading.ThreadPriority.BelowNormal;
            worker.Start();
        }

        private static P2sfFontData GetOrDecodeFaceDataThreadSafe(FontPackInfo pack, string canonicalName)
        {
            lock (s_DecodeLock)
            {
                P2sfFontData decoded;
                if (pack.DecodedFaces.TryGetValue(canonicalName, out decoded) &&
                    decoded != null && decoded.AtlasRaw != null && decoded.Glyphs != null && decoded.KerningPairs != null)
                {
                    return decoded;
                }
                string fileName;
                if (!s_FaceFileMap.TryGetValue(canonicalName, out fileName))
                {
                    return null;
                }
                string fullPath = Path.Combine(pack.DirectoryPath, fileName);
                if (!File.Exists(fullPath))
                {
                    ModLogger.Warn("Missing .tmpsdf file: " + fullPath);
                    return null;
                }
                try
                {
                    decoded = TmpSdfFontLoader.ParseP2sfFile(fullPath);
                    pack.DecodedFaces[canonicalName] = decoded;
                    return decoded;
                }
                catch (Exception ex)
                {
                    ModLogger.Error("Failed parsing P2SF " + fullPath + ": " + ex);
                    return null;
                }
            }
        }

        /// <summary>
        /// Lazily decodes (or consumes pre-decoded RAM buffer) and instantiates a specific canonical face,
        /// then immediately frees the 4.2 MB raw atlas &amp; glyph/kerning staging arrays to save ~45-90 MB RAM.
        /// </summary>
        public static TMP_FontAsset GetOrLoadPackFont(string packId, string canonicalName, TMP_FontAsset fallbackVanilla)
        {
            if (string.IsNullOrEmpty(canonicalName))
            {
                return null;
            }
            FontPackInfo pack = GetPackById(packId);
            if (pack == null)
            {
                return null;
            }

            TMP_FontAsset existing;
            if (pack.ClonedFonts.TryGetValue(canonicalName, out existing) && existing != null)
            {
                return existing;
            }

            if (fallbackVanilla != null)
            {
                RegisterVanillaFont(fallbackVanilla);
            }

            TMP_FontAsset vanilla = GetVanillaFont(canonicalName);
            if (vanilla == null)
            {
                vanilla = fallbackVanilla;
            }
            if (vanilla == null || vanilla.material == null)
            {
                return null;
            }

            P2sfFontData decoded = GetOrDecodeFaceDataThreadSafe(pack, canonicalName);
            if (decoded == null)
            {
                return null;
            }

            try
            {
                int glyphCount = decoded.Glyphs != null ? decoded.Glyphs.Length : 0;
                int kernCount = decoded.KerningPairs != null ? decoded.KerningPairs.Length : 0;

                TMP_FontAsset clone = TmpSdfFontLoader.InstantiateFromVanilla(decoded, vanilla, s_OurMaterialIds);
                if (clone == null)
                {
                    return null;
                }
                pack.ClonedFonts[canonicalName] = clone;
                s_OurFontIdToCanonical[clone.GetInstanceID()] = canonicalName;
                pack.LoadedFaceCount = pack.ClonedFonts.Count;
                pack.IsLoaded = true;

                lock (s_DecodeLock)
                {
                    pack.InstantiatedFaceNames.Add(canonicalName);
                    TmpSdfFontLoader.ReleaseHeavyPayloadBuffers(decoded);
                }

                // Link fontWeights[4].italicTypeface / [7].regularTypeface / [7].italicTypeface
                // and any canonical fallbackFontAssets to SAME-PACK clones per font_pack_contract.json!
                LinkPackFontWeights(pack, canonicalName, decoded, clone);
                LinkPackFallbacks(pack, canonicalName, clone);

                ModLogger.Info(string.Format(
                    "Instantiated TMP SDF [{0}] {1} ({2} glyphs, {3} kerns, gradScale={4}, illum={5}, lnums=0x{6:X})",
                    pack.Id, canonicalName, glyphCount, kernCount,
                    decoded.GradientScale, decoded.IsIlluminated, decoded.LnumsStartAt));
                return clone;
            }
            catch (Exception ex)
            {
                ModLogger.Error("InstantiateFromVanilla failed for " + pack.Id + "/" + canonicalName + ": " + ex);
                return null;
            }
        }

        private static void LinkPackFontWeights(FontPackInfo pack, string canonicalName, P2sfFontData data, TMP_FontAsset clone)
        {
            if (clone == null || clone.fontWeights == null || data == null)
            {
                return;
            }
            if (string.IsNullOrEmpty(data.Weight4ItalicName) &&
                string.IsNullOrEmpty(data.Weight7RegularName) &&
                string.IsNullOrEmpty(data.Weight7ItalicName))
            {
                return;
            }

            if (clone.fontWeights.Length > 4 && !string.IsNullOrEmpty(data.Weight4ItalicName))
            {
                TMP_FontAsset w4i = GetOrLoadPackFont(pack.Id, data.Weight4ItalicName, clone.fontWeights[4].italicTypeface);
                if (w4i != null)
                {
                    clone.fontWeights[4].italicTypeface = w4i;
                }
            }
            if (clone.fontWeights.Length > 7)
            {
                if (!string.IsNullOrEmpty(data.Weight7RegularName))
                {
                    TMP_FontAsset w7r = GetOrLoadPackFont(pack.Id, data.Weight7RegularName, clone.fontWeights[7].regularTypeface);
                    if (w7r != null)
                    {
                        clone.fontWeights[7].regularTypeface = w7r;
                    }
                }
                if (!string.IsNullOrEmpty(data.Weight7ItalicName))
                {
                    TMP_FontAsset w7i = GetOrLoadPackFont(pack.Id, data.Weight7ItalicName, clone.fontWeights[7].italicTypeface);
                    if (w7i != null)
                    {
                        clone.fontWeights[7].italicTypeface = w7i;
                    }
                }
            }
        }

        private static void LinkPackFallbacks(FontPackInfo pack, string canonicalName, TMP_FontAsset clone)
        {
            if (clone == null || clone.fallbackFontAssets == null || clone.fallbackFontAssets.Count == 0)
            {
                return;
            }
            for (int i = 0; i < clone.fallbackFontAssets.Count; i++)
            {
                TMP_FontAsset fb = clone.fallbackFontAssets[i];
                if (fb == null)
                {
                    continue;
                }
                string fbCanonical = s_OurFontIdToCanonical.ContainsKey(fb.GetInstanceID())
                    ? s_OurFontIdToCanonical[fb.GetInstanceID()]
                    : NormalizeFontName(fb.name);
                if (string.IsNullOrEmpty(fbCanonical) ||
                    string.Equals(fbCanonical, canonicalName, StringComparison.Ordinal))
                {
                    continue;
                }
                TMP_FontAsset fbClone = GetOrLoadPackFont(pack.Id, fbCanonical, fb);
                if (fbClone != null)
                {
                    clone.fallbackFontAssets[i] = fbClone;
                }
            }
        }

        internal static UIDynamicFontManager.FontClass MapFontToFontClass(TMP_FontAsset font)
        {
            if (font == null)
            {
                return UIDynamicFontManager.FontClass.None;
            }
            string canonical;
            if (!s_OurFontIdToCanonical.TryGetValue(font.GetInstanceID(), out canonical))
            {
                string trimmed = string.IsNullOrEmpty(font.name) ? string.Empty : font.name.Trim();
                if (trimmed.EndsWith(" (Instance)", StringComparison.Ordinal))
                {
                    trimmed = trimmed.Substring(0, trimmed.Length - 11).Trim();
                }
                if (string.Equals(trimmed, "EspinosaNova-Ornaments SDF", StringComparison.OrdinalIgnoreCase))
                {
                    return UIDynamicFontManager.FontClass.EspinosaOrnaments;
                }
                canonical = NormalizeFontName(trimmed);
            }
            if (string.IsNullOrEmpty(canonical))
            {
                return UIDynamicFontManager.FontClass.None;
            }
            if (string.Equals(canonical, "EspinosaNova-Regular SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.EspinosaRegular;
            if (string.Equals(canonical, "EspinosaNova-Titling SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.EspinosaTitling;
            if (string.Equals(canonical, "EspinosaNova-CapitularIV SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.EspinosaCapitularIV;
            if (string.Equals(canonical, "EspinosaNova-RotundaBoldAlt SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.EspinosaRotunda;
            if (string.Equals(canonical, "EspinosaNova-BoldItalic SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.EspinosaBoldItalic;
            if (string.Equals(canonical, "BerkshireSwash-Regular SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.Berkshire;
            if (string.Equals(canonical, "ARIAL SDF", StringComparison.Ordinal))
                return UIDynamicFontManager.FontClass.Arial;
            return UIDynamicFontManager.FontClass.None;
        }

        private static float GetGradientScaleForFace(string packId, string canonicalName)
        {
            FontPackInfo pack = GetPackById(packId);
            P2sfFontData decoded;
            if (pack != null && pack.DecodedFaces.TryGetValue(canonicalName, out decoded) && decoded != null)
            {
                return decoded.GradientScale;
            }
            return string.Equals(canonicalName, "ARIAL SDF", StringComparison.OrdinalIgnoreCase) ? 10.0f : 6.0f;
        }

        /// <summary>
        /// Identifies any Material owned by PoE2VietHoa — including runtime TMP_Text.CreateMaterialInstance
        /// " (Instance)" clones created from our pack materials (e.g. ShipNameTextureGenerator) whose
        /// InstanceIDs are not in s_OurMaterialIds!
        /// </summary>
        public static bool IsOurMaterial(Material mat)
        {
            if (mat == null)
            {
                return false;
            }
            if (s_OurMaterialIds.Contains(mat.GetInstanceID()))
            {
                return true;
            }
            string name = mat.name;
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }
            return name.IndexOf(" [" + ConfigManager.PackIdEspinosa + "]", StringComparison.Ordinal) >= 0 ||
                   name.IndexOf(":" + ConfigManager.PackIdEspinosa + "]", StringComparison.Ordinal) >= 0 ||
                   name.IndexOf(" [" + ConfigManager.PackIdBeVietnamPro + "]", StringComparison.Ordinal) >= 0 ||
                   name.IndexOf(":" + ConfigManager.PackIdBeVietnamPro + "]", StringComparison.Ordinal) >= 0;
        }

        /// <summary>
        /// Unwraps UIPanel's generated clipping material clone back to its true OriginalMaterial.
        /// Fast-paths away 99%+ of TMP labels during MasterUI/scene loading because UIPanel only
        /// creates wrapper clones named "... (UIPanel)" and never wraps default font materials.
        /// </summary>
        private static Material UnwrapPanelMaterial(TMP_Text label, Material mat, TMP_FontAsset currentFont)
        {
            if (mat == null)
            {
                return null;
            }
            if (s_OurMaterialIds.Contains(mat.GetInstanceID()))
            {
                return mat;
            }
            if (currentFont != null && mat == currentFont.material)
            {
                return mat;
            }
            string matName = mat.name;
            if (string.IsNullOrEmpty(matName) || matName.IndexOf(" (UIPanel)", StringComparison.Ordinal) < 0)
            {
                return mat;
            }
            if (label != null &&
                s_PanelTmpMaterialsField != null && s_GenMatOriginalField != null && s_GenMatNewField != null)
            {
                UIPanel panel = null;
                try
                {
                    if (s_TmpParentPanelProp != null)
                    {
                        panel = s_TmpParentPanelProp.GetValue(label, null) as UIPanel;
                    }
                }
                catch
                {
                    panel = null;
                }
                if (panel == null && s_TmpParentPanelField != null)
                {
                    panel = s_TmpParentPanelField.GetValue(label) as UIPanel;
                }
                if (panel != null)
                {
                    IList list = s_PanelTmpMaterialsField.GetValue(panel) as IList;
                    if (list != null)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            object gm = list[i];
                            if (gm == null)
                            {
                                continue;
                            }
                            Material newMat = s_GenMatNewField.GetValue(gm) as Material;
                            if (newMat == mat)
                            {
                                Material origMat = s_GenMatOriginalField.GetValue(gm) as Material;
                                if (origMat != null)
                                {
                                    return origMat;
                                }
                            }
                        }
                    }
                }
            }
            return mat;
        }

        private static bool IsDefaultFontMaterial(TMP_FontAsset vanillaFont, string canonicalName, Material mat)
        {
            if (mat == null)
            {
                return true;
            }
            if (vanillaFont != null && vanillaFont.material != null)
            {
                if (mat == vanillaFont.material)
                {
                    return true;
                }
                if (string.Equals(mat.name, vanillaFont.material.name, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            if (!string.IsNullOrEmpty(canonicalName))
            {
                if (string.Equals(mat.name, canonicalName + " Material", StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Creates or retrieves a cached clone of a special vanilla preset material (World-Map-Water,
        /// GLOW_ON, Metal BEVEL_ON, ShipName, DropShadow, Outline, Credits) preserving its EXACT
        /// shader, keywords, renderQueue, and preset _WeightNormal/_WeightBold, syncing ONLY the 4
        /// atlas-geometry uniforms (_MainTex, _TextureWidth, _TextureHeight, _GradientScale) plus
        /// ShaderUtilities.UpdateShaderRatios().
        /// </summary>
        private static Material GetOrCreateSyncedPresetMaterial(
            Material origPresetMat,
            TMP_FontAsset targetPackFont,
            string canonicalName,
            string packId)
        {
            if (origPresetMat == null || targetPackFont == null || targetPackFont.atlas == null)
            {
                return null;
            }

            long cacheKey = (((long)origPresetMat.GetInstanceID()) << 32) | ((uint)targetPackFont.GetInstanceID());
            Material cached;
            if (s_SyncedPresetCache.TryGetValue(cacheKey, out cached) && cached != null)
            {
                return cached;
            }

            if (!ShaderUtilities.isInitialized)
            {
                ShaderUtilities.GetShaderPropertyIDs();
            }

            Material clone = new Material(origPresetMat);
            clone.name = origPresetMat.name + " [" + canonicalName + ":" + packId + "]";
            clone.hideFlags = HideFlags.DontUnloadUnusedAsset;

            // Sync ONLY the 4 atlas-geometry uniforms per font_pack_contract.json presetMaterialSyncRule!
            clone.SetTexture(ShaderUtilities.ID_MainTex, targetPackFont.atlas);
            if (clone.HasProperty(ShaderUtilities.ID_TextureWidth))
            {
                clone.SetFloat(ShaderUtilities.ID_TextureWidth, (float)targetPackFont.atlas.width);
            }
            if (clone.HasProperty(ShaderUtilities.ID_TextureHeight))
            {
                clone.SetFloat(ShaderUtilities.ID_TextureHeight, (float)targetPackFont.atlas.height);
            }
            if (clone.HasProperty(ShaderUtilities.ID_GradientScale))
            {
                clone.SetFloat(ShaderUtilities.ID_GradientScale, GetGradientScaleForFace(packId, canonicalName));
            }
            ShaderUtilities.UpdateShaderRatios(clone);

            s_OurMaterialIds.Add(clone.GetInstanceID());
            s_SyncedPresetCache[cacheKey] = clone;
            return clone;
        }

        /// <summary>
        /// Tracks a TMP_Text label's original vanilla font & preset material and swaps m_fontAsset
        /// to the active pack's clone (or restores vanilla in EN mode).
        /// </summary>
        internal static PresetRestoreState PrepareLabelBeforeLoadFontAsset(TMP_Text label, Material currentMat)
        {
            PresetRestoreState state = new PresetRestoreState();
            if (label == null || s_TmpFontAssetField == null)
            {
                return state;
            }

            TMP_FontAsset currentFont = s_TmpFontAssetField.GetValue(label) as TMP_FontAsset;
            if (currentFont == null)
            {
                currentFont = TMP_Settings.defaultFontAsset;
                if (currentFont == null)
                {
                    currentFont = GetVanillaFont("ARIAL SDF");
                    if (currentFont == null)
                    {
                        return state;
                    }
                }
            }

            int labelId = label.GetInstanceID();
            int curFontId = currentFont.GetInstanceID();
            if (s_IgnoredFontIds.Contains(curFontId))
            {
                return state;
            }
            string canonical;
            bool isOurFont = s_OurFontIdToCanonical.TryGetValue(curFontId, out canonical);
            if (!isOurFont)
            {
                canonical = NormalizeFontName(currentFont.name);
            }

            if (string.IsNullOrEmpty(canonical))
            {
                s_IgnoredFontIds.Add(curFontId);
                return state;
            }

            if (!isOurFont)
            {
                RegisterVanillaFont(currentFont);
            }

            Material unwrappedMat = UnwrapPanelMaterial(label, currentMat, currentFont);
            bool isOurMat = IsOurMaterial(unwrappedMat);

            TrackedTmpLabel tracked;
            if (!s_TrackedLabels.TryGetValue(labelId, out tracked) || tracked == null)
            {
                tracked = new TrackedTmpLabel();
                tracked.LabelRef = new WeakReference(label);
                tracked.CanonicalName = canonical;
                tracked.OriginalFont = isOurFont ? GetVanillaFont(canonical) : currentFont;
                tracked.OriginalFontSize = label.fontSize;
                tracked.OriginalFontSizeMax = label.fontSizeMax;
                tracked.HasDynamicFontSize = (label.GetComponent<UIDynamicFontSize>() != null);

                if (unwrappedMat != null && !isOurMat && !unwrappedMat.name.EndsWith(" (UIPanel)", StringComparison.Ordinal))
                {
                    tracked.OriginalPresetMaterial = unwrappedMat;
                    tracked.IsCustomPreset = !IsDefaultFontMaterial(tracked.OriginalFont, canonical, unwrappedMat);
                }
                s_TrackedLabels[labelId] = tracked;
            }
            else
            {
                if (tracked.LabelRef == null || !tracked.LabelRef.IsAlive)
                {
                    tracked.LabelRef = new WeakReference(label);
                }
                if (tracked.IsCustomPreset && tracked.OriginalPresetMaterial == null)
                {
                    tracked.IsCustomPreset = false;
                }

                // Update canonical name if game logic legitimately changed this label's FontClass
                if (!string.Equals(tracked.CanonicalName, canonical, StringComparison.Ordinal))
                {
                    tracked.CanonicalName = canonical;
                    tracked.OriginalFont = isOurFont ? GetVanillaFont(canonical) : currentFont;
                }
                else if (tracked.OriginalFont == null && !isOurFont)
                {
                    tracked.OriginalFont = currentFont;
                }

                // If game code assigned a brand-new vanilla preset material, capture it
                if (unwrappedMat != null && !isOurMat && !unwrappedMat.name.EndsWith(" (UIPanel)", StringComparison.Ordinal))
                {
                    TMP_FontAsset origFont = (tracked.OriginalFont != null) ? tracked.OriginalFont : GetVanillaFont(canonical);
                    bool isCustom = !IsDefaultFontMaterial(origFont, canonical, unwrappedMat);
                    if (isCustom)
                    {
                        tracked.OriginalPresetMaterial = unwrappedMat;
                        tracked.IsCustomPreset = true;
                    }
                }
            }

            if (ConfigManager.Mode == LocalizationMode.EN)
            {
                TMP_FontAsset vanilla = (tracked.OriginalFont != null) ? tracked.OriginalFont : GetVanillaFont(canonical);
                if (vanilla != null && currentFont != vanilla)
                {
                    s_TmpFontAssetField.SetValue(label, vanilla);
                }
                if (tracked.IsCustomPreset && tracked.OriginalPresetMaterial != null)
                {
                    state.DesiredPresetMaterial = tracked.OriginalPresetMaterial;
                }
                if (!s_InLiveApply && !tracked.HasDynamicFontSize)
                {
                    state.ApplyStandaloneScale = true;
                    state.TargetFontSize = tracked.OriginalFontSize;
                    state.TargetFontSizeMax = tracked.OriginalFontSizeMax;
                }
                return state;
            }

            string packId = ConfigManager.Font;
            TMP_FontAsset packFont = GetOrLoadPackFont(packId, canonical, tracked.OriginalFont);
            if (packFont == null)
            {
                return state;
            }

            if (currentFont != packFont)
            {
                s_TmpFontAssetField.SetValue(label, packFont);
            }

            if (tracked.IsCustomPreset && tracked.OriginalPresetMaterial != null)
            {
                state.DesiredPresetMaterial = GetOrCreateSyncedPresetMaterial(
                    tracked.OriginalPresetMaterial, packFont, canonical, packId);
            }

            if (!s_InLiveApply && !tracked.HasDynamicFontSize)
            {
                float modScale = ConfigManager.GetScaleForFont(packId);
                state.ApplyStandaloneScale = true;
                state.TargetFontSize = tracked.OriginalFontSize * modScale;
                state.TargetFontSizeMax = tracked.OriginalFontSizeMax * modScale;
            }

            return state;
        }

        private static void ApplyInlineStandaloneScale(TMP_Text label, PresetRestoreState state)
        {
            if (!state.ApplyStandaloneScale || label == null)
            {
                return;
            }
            if (state.TargetFontSize > 0f && Math.Abs(label.fontSize - state.TargetFontSize) > 0.05f)
            {
                label.fontSize = state.TargetFontSize;
            }
            if (label.enableAutoSizing && state.TargetFontSizeMax > 0f &&
                Math.Abs(label.fontSizeMax - state.TargetFontSizeMax) > 0.05f)
            {
                label.fontSizeMax = state.TargetFontSizeMax;
                if (label.fontSizeMin > label.fontSizeMax)
                {
                    label.fontSizeMin = label.fontSizeMax;
                }
            }
        }

        internal static void ApplyPresetAfterLoadFontAsset(TextMeshPro label, PresetRestoreState state)
        {
            if (label == null)
            {
                return;
            }
            ApplyInlineStandaloneScale(label, state);
            if (state.DesiredPresetMaterial == null)
            {
                return;
            }
            try
            {
                Renderer r = (s_TmpRendererField != null)
                    ? (s_TmpRendererField.GetValue(label) as Renderer)
                    : label.renderer;
                Material mat = state.DesiredPresetMaterial;
                if (r != null)
                {
                    label.ChangeMaterial(r, ref mat);
                }
                if (mat != null && mat.HasProperty(ShaderUtilities.ShaderTag_ZTestMode))
                {
                    mat.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, 4f);
                }
                if (s_TmpSharedMaterialField != null)
                {
                    s_TmpSharedMaterialField.SetValue(label, mat);
                }
                if (s_TmpPaddingField != null && s_TmpGetPaddingMethod != null)
                {
                    object pad = s_TmpGetPaddingMethod.Invoke(label, null);
                    if (pad is float)
                    {
                        s_TmpPaddingField.SetValue(label, (float)pad);
                    }
                }
                if (s_TmpIsMaskingEnabledField != null && mat != null)
                {
                    s_TmpIsMaskingEnabledField.SetValue(label, ShaderUtilities.IsMaskingEnabled(mat));
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("ApplyPresetAfterLoadFontAsset(TMP) warning: " + ex.Message);
            }
        }

        internal static void ApplyPresetAfterLoadFontAsset(TextMeshProUGUI label, PresetRestoreState state)
        {
            if (label == null)
            {
                return;
            }
            ApplyInlineStandaloneScale(label, state);
            if (state.DesiredPresetMaterial == null)
            {
                return;
            }
            try
            {
                if (s_TmpSharedMaterialField != null)
                {
                    s_TmpSharedMaterialField.SetValue(label, state.DesiredPresetMaterial);
                }
                if (s_TmpUguiBaseMaterialField != null)
                {
                    s_TmpUguiBaseMaterialField.SetValue(label, state.DesiredPresetMaterial);
                }
                if (s_TmpPaddingField != null && s_TmpGetPaddingMethod != null)
                {
                    object pad = s_TmpGetPaddingMethod.Invoke(label, null);
                    if (pad is float)
                    {
                        s_TmpPaddingField.SetValue(label, (float)pad);
                    }
                }
                label.SetMaterialDirty();
                if (label.gameObject.activeInHierarchy && label.enabled)
                {
                    label.RecalculateMasking();
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("ApplyPresetAfterLoadFontAsset(TMPUGUI) warning: " + ex.Message);
            }
        }

        internal static bool IsLoadedSceneObject(Component c)
        {
            if (c == null)
            {
                return false;
            }
            GameObject go = c.gameObject;
            if (go == null)
            {
                return false;
            }
            UnityEngine.SceneManagement.Scene sc = go.scene;
            return sc.IsValid() && sc.isLoaded;
        }

        internal static bool IsTmpAwake(TMP_Text lbl)
        {
            if (lbl == null)
            {
                return false;
            }
            if (s_TmpIsAwakeField != null)
            {
                object val = s_TmpIsAwakeField.GetValue(lbl);
                if (val is bool && !(bool)val)
                {
                    return false;
                }
            }
            return true;
        }

        internal static bool CanSafelyForceMeshUpdate(TMP_Text lbl)
        {
            if (!IsLoadedSceneObject(lbl) || !IsTmpAwake(lbl))
            {
                return false;
            }
            if (!lbl.gameObject.activeInHierarchy || !lbl.enabled)
            {
                return false;
            }
            TMP_FontAsset font = lbl.font;
            if (font == null || font.characterDictionary == null)
            {
                return false;
            }
            Mesh mesh = (s_TmpMeshField != null)
                ? (s_TmpMeshField.GetValue(lbl) as Mesh)
                : null;
            if (mesh == null)
            {
                return false;
            }
            TextMeshPro tmp = lbl as TextMeshPro;
            if (tmp != null)
            {
                Renderer r = (s_TmpRendererField != null)
                    ? (s_TmpRendererField.GetValue(tmp) as Renderer)
                    : tmp.renderer;
                MeshFilter mf = (s_TmpMeshFilterField != null)
                    ? (s_TmpMeshFilterField.GetValue(tmp) as MeshFilter)
                    : null;
                if (r == null || mf == null || mf.sharedMesh == null || r.sharedMaterial == null)
                {
                    return false;
                }
                return true;
            }
            TextMeshProUGUI ugui = lbl as TextMeshProUGUI;
            if (ugui != null)
            {
                CanvasRenderer cr = (s_TmpUguiCanvasRendererField != null)
                    ? (s_TmpUguiCanvasRendererField.GetValue(ugui) as CanvasRenderer)
                    : ugui.canvasRenderer;
                Canvas cv = (s_TmpUguiCanvasField != null)
                    ? (s_TmpUguiCanvasField.GetValue(ugui) as Canvas)
                    : ugui.canvas;
                if (cr == null || cv == null)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsDeadWeakUnityObject(WeakReference wr)
        {
            if (wr == null || !wr.IsAlive)
            {
                return true;
            }
            UnityEngine.Object obj = wr.Target as UnityEngine.Object;
            return obj == null;
        }

        public static void PruneDestroyedTrackingEntries()
        {
            try
            {
                if (s_TrackedLabels.Count > 0)
                {
                    List<int> dead = null;
                    foreach (KeyValuePair<int, TrackedTmpLabel> kv in s_TrackedLabels)
                    {
                        if (kv.Value == null || IsDeadWeakUnityObject(kv.Value.LabelRef))
                        {
                            if (dead == null) dead = new List<int>();
                            dead.Add(kv.Key);
                        }
                    }
                    if (dead != null)
                    {
                        for (int i = 0; i < dead.Count; i++)
                        {
                            s_TrackedLabels.Remove(dead[i]);
                        }
                    }
                }

                if (s_OriginalCapitularLocalPos.Count > 0)
                {
                    List<int> deadCap = null;
                    foreach (KeyValuePair<int, TrackedCapitularPos> kv in s_OriginalCapitularLocalPos)
                    {
                        if (kv.Value == null || IsDeadWeakUnityObject(kv.Value.LabelRef))
                        {
                            if (deadCap == null) deadCap = new List<int>();
                            deadCap.Add(kv.Key);
                        }
                    }
                    if (deadCap != null)
                    {
                        for (int i = 0; i < deadCap.Count; i++)
                        {
                            s_OriginalCapitularLocalPos.Remove(deadCap[i]);
                        }
                    }
                }

                if (s_SyncedPresetCache.Count > 0)
                {
                    List<long> deadPreset = null;
                    foreach (KeyValuePair<long, Material> kv in s_SyncedPresetCache)
                    {
                        if (kv.Value == null)
                        {
                            if (deadPreset == null) deadPreset = new List<long>();
                            deadPreset.Add(kv.Key);
                        }
                    }
                    if (deadPreset != null)
                    {
                        for (int i = 0; i < deadPreset.Count; i++)
                        {
                            s_SyncedPresetCache.Remove(deadPreset[i]);
                        }
                    }
                }

                if (s_IgnoredFontIds.Count > 0)
                {
                    s_IgnoredFontIds.Clear();
                }

                if (s_VanillaByCanonical.Count > 0)
                {
                    List<string> deadVanilla = null;
                    foreach (KeyValuePair<string, TMP_FontAsset> kv in s_VanillaByCanonical)
                    {
                        if (kv.Value == null)
                        {
                            if (deadVanilla == null) deadVanilla = new List<string>();
                            deadVanilla.Add(kv.Key);
                        }
                    }
                    if (deadVanilla != null)
                    {
                        for (int i = 0; i < deadVanilla.Count; i++)
                        {
                            s_VanillaByCanonical.Remove(deadVanilla[i]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("PruneDestroyedTrackingEntries warning: " + ex.Message);
            }
        }

        /// <summary>
        /// Ultra-light scene-load hook safe to execute synchronously inside SceneManager.sceneLoaded
        /// without adding noticeable main-thread load time (avoids Windows AppHangB1 5s timeout on HDD/USB).
        /// Active scene TMP labels are already swapped inline by Patch_UIDynamicFontManager_GetBaseFont and
        /// Patch_TextMeshPro_LoadFontAsset; any remaining standalone/capitular labels are caught cleanly by
        /// RunDeferredPostSceneCatchUp() in Update() once loading finishes.
        /// </summary>
        public static void OnSceneLoadedLightweight(bool pruneDestroyed)
        {
            if (pruneDestroyed)
            {
                PruneDestroyedTrackingEntries();
            }
            DiscoverVanillaFonts(false);
        }

        /// <summary>
        /// Single deferred catch-up sweep executed once in Update() after a scene finishes loading
        /// and Windows has pumped messages (catches standalone labels &amp; syncs UICapitularLabel alignment
        /// without redundantly calling ForceMeshUpdate on already-swapped active labels).
        /// </summary>
        public static void RunDeferredPostSceneCatchUp()
        {
            if (s_InLiveApply)
            {
                return;
            }
            try
            {
                DiscoverVanillaFonts(true);
                if (ConfigManager.Mode != LocalizationMode.EN)
                {
                    SweepAllSceneTmpLabels(false);
                }
                RefreshAllCapitularLabels();
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RunDeferredPostSceneCatchUp warning: " + ex.Message);
            }
        }

        public static void OnSceneLoaded()
        {
            EnsureOverlayFontsLoaded();
            PruneDestroyedTrackingEntries();
            DiscoverVanillaFonts(true);
            ApplyActiveFontLive();
        }

        /// <summary>
        /// Applies the active font pack (or restores vanilla in EN mode) and per-pack FontScale
        /// across all live UIDynamicFontSize instances, standalone TextMeshPro/TextMeshProUGUI labels,
        /// UIPanel material caches, and UICapitularLabel drop caps.
        /// </summary>
        public static void ApplyActiveFontLive()
        {
            if (s_InLiveApply)
            {
                return;
            }
            s_InLiveApply = true;
            try
            {
                DiscoverVanillaFonts();

                // 1. Refresh all UIDynamicFontSize-managed labels via game's native reloader
                try
                {
                    UIDynamicFontSize.ReloadAllFonts();
                }
                catch (Exception ex)
                {
                    ModLogger.Warn("UIDynamicFontSize.ReloadAllFonts warning: " + ex.Message);
                }

                // 2. Sweep ALL scene TextMeshPro & TextMeshProUGUI (catches 21+ standalone labels
                //    such as LoadingText, SubTitleText, WorldMap island labels, Credits, etc.)
                SweepAllSceneTmpLabels(true);

                // 3. Clean stale UIPanel material clones and refresh clipping uniforms
                RefreshAllUIPanels();

                // 4. Two-way UICapitularLabel sync (EspinosaNova_VH <-> BeVietnamPro)
                RefreshAllCapitularLabels();
            }
            catch (Exception ex)
            {
                ModLogger.Error("ApplyActiveFontLive failed: " + ex);
            }
            finally
            {
                s_InLiveApply = false;
            }
        }

        public static void SweepStandaloneLabelsIfNeeded()
        {
            if (s_InLiveApply || ConfigManager.Mode == LocalizationMode.EN)
            {
                return;
            }
            try
            {
                SweepAllSceneTmpLabels(false);
            }
            catch
            {
            }
        }

        private static void SweepAllSceneTmpLabels(bool forceRefreshAll)
        {
            string packId = ConfigManager.Font;
            float modScale = (ConfigManager.Mode == LocalizationMode.EN)
                ? 1.0f
                : ConfigManager.GetScaleForFont(packId);

            TextMeshPro[] tmps = Resources.FindObjectsOfTypeAll<TextMeshPro>();
            for (int i = 0; i < tmps.Length; i++)
            {
                TextMeshPro lbl = tmps[i];
                if (!IsLoadedSceneObject(lbl) || !IsTmpAwake(lbl))
                {
                    continue;
                }
                try
                {
                    RefreshSingleTmpLabel(lbl, packId, modScale, forceRefreshAll, false);
                }
                catch (Exception ex)
                {
                    string lblName = (lbl != null) ? lbl.name : "<destroyed>";
                    ModLogger.Warn("SweepAllSceneTmpLabels(TMP) warning on '" + lblName + "': " + ex.Message);
                }
            }

            TextMeshProUGUI[] tmpUguis = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            for (int i = 0; i < tmpUguis.Length; i++)
            {
                TextMeshProUGUI lbl = tmpUguis[i];
                if (!IsLoadedSceneObject(lbl) || !IsTmpAwake(lbl))
                {
                    continue;
                }
                try
                {
                    RefreshSingleTmpLabel(lbl, packId, modScale, forceRefreshAll, true);
                }
                catch (Exception ex)
                {
                    string lblName = (lbl != null) ? lbl.name : "<destroyed>";
                    ModLogger.Warn("SweepAllSceneTmpLabels(TMPUGUI) warning on '" + lblName + "': " + ex.Message);
                }
            }
        }

        private static void RefreshSingleTmpLabel(TMP_Text lbl, string packId, float modScale, bool forceRefreshAll, bool isUgui)
        {
            TMP_FontAsset cur = lbl.font;
            if (cur == null)
            {
                return;
            }

            int id = lbl.GetInstanceID();
            int curFontId = cur.GetInstanceID();
            if (s_IgnoredFontIds.Contains(curFontId))
            {
                return;
            }
            string canonical;
            bool isOurFont = s_OurFontIdToCanonical.TryGetValue(curFontId, out canonical);
            if (!isOurFont)
            {
                canonical = NormalizeFontName(cur.name);
            }
            if (string.IsNullOrEmpty(canonical))
            {
                s_IgnoredFontIds.Add(curFontId);
                return;
            }

            TMP_FontAsset desired;
            if (ConfigManager.Mode == LocalizationMode.EN)
            {
                TrackedTmpLabel tr;
                desired = (s_TrackedLabels.TryGetValue(id, out tr) && tr != null && tr.OriginalFont != null)
                    ? tr.OriginalFont
                    : GetVanillaFont(canonical);
            }
            else
            {
                desired = GetOrLoadPackFont(packId, canonical, isOurFont ? null : cur);
            }

            bool fontChanged = (desired != null && cur != desired);
            bool needsStandaloneScale = false;
            TrackedTmpLabel tracked = null;
            if (s_TrackedLabels.TryGetValue(id, out tracked) && tracked != null && !tracked.HasDynamicFontSize)
            {
                float expectedSize = tracked.OriginalFontSize * modScale;
                if (Math.Abs(lbl.fontSize - expectedSize) > 0.05f)
                {
                    needsStandaloneScale = true;
                }
            }
            if (!forceRefreshAll && !fontChanged && !needsStandaloneScale)
            {
                return;
            }

            if (fontChanged)
            {
                // Setting lbl.font invokes LoadFontAsset() which runs our Prefix+Postfix preset material sync
                lbl.font = desired;
                s_TrackedLabels.TryGetValue(id, out tracked);
            }

            // Apply mod scale cleanly on standalone labels (UIDynamicFontSize labels are scaled in Patch_UIDynamicFontSize_SetFont)
            if (tracked != null && !tracked.HasDynamicFontSize)
            {
                float targetSize = tracked.OriginalFontSize * modScale;
                if (Math.Abs(lbl.fontSize - targetSize) > 0.05f)
                {
                    lbl.fontSize = targetSize;
                }
                if (lbl.enableAutoSizing)
                {
                    if (tracked.OriginalFontSizeMax <= 0f && lbl.fontSizeMax > 0f)
                    {
                        tracked.OriginalFontSizeMax = lbl.fontSizeMax;
                    }
                    if (tracked.OriginalFontSizeMax > 0f)
                    {
                        float targetMax = tracked.OriginalFontSizeMax * modScale;
                        if (Math.Abs(lbl.fontSizeMax - targetMax) > 0.05f)
                        {
                            lbl.fontSizeMax = targetMax;
                        }
                    }
                }
            }

            // CRITICAL Deadfire Asset-Store TMP guardrail: NEVER call ForceMeshUpdate(bool)
            // (which ignores false and forces m_ignoreActiveState=true). Strictly call 0-arg
            // ForceMeshUpdate() ONLY in Update() when loaded, awake, activeInHierarchy, enabled,
            // and backed by valid Renderer/MeshFilter/Mesh!
            if (CanSafelyForceMeshUpdate(lbl))
            {
                lbl.ForceMeshUpdate();
                if (isUgui)
                {
                    TextMeshProUGUI ugui = lbl as TextMeshProUGUI;
                    if (ugui != null)
                    {
                        ugui.RecalculateMasking();
                    }
                }
            }
        }

        private static void RefreshAllUIPanels()
        {
            UIPanel[] panels = Resources.FindObjectsOfTypeAll<UIPanel>();
            for (int i = 0; i < panels.Length; i++)
            {
                UIPanel p = panels[i];
                if (!IsLoadedSceneObject(p))
                {
                    continue;
                }
                try
                {
                    p.CleanUnusedTextMeshMaterials();
                    if (s_PanelUpdateTmpMaterialsMethod != null)
                    {
                        s_PanelUpdateTmpMaterialsMethod.Invoke(p, null);
                    }
                }
                catch
                {
                }
            }
        }

        public static void SyncCapitularLabel(UICapitularLabel cap)
        {
            if (cap == null || cap.CapitalLabel == null)
            {
                return;
            }
            try
            {
                if (cap.LowerLabel != null)
                {
                    string capText = cap.CapitalLabel.text;
                    string desiredLower = string.Empty;
                    if (!string.IsNullOrEmpty(capText) && char.IsLetter(capText[0]))
                    {
                        bool isIlluminated = (cap.LowerLabel.font != null && cap.LowerLabel.font.IsIlluminated);
                        if (isIlluminated)
                        {
                            char lowerChar = char.ToLower(capText[0], TextUtils.CurrentCulture);
                            if (cap.LowerLabel.font.HasCharacter(lowerChar))
                            {
                                desiredLower = lowerChar.ToString();
                            }
                        }
                    }

                    if (!string.Equals(cap.LowerLabel.text, desiredLower, StringComparison.Ordinal))
                    {
                        cap.LowerLabel.text = desiredLower;
                    }
                    if (cap.LowerLabel2 != null && !string.Equals(cap.LowerLabel2.text, desiredLower, StringComparison.Ordinal))
                    {
                        cap.LowerLabel2.text = desiredLower;
                    }

                    if (cap.CapitalLabel.font != null && cap.CapitalLabel.font.IsIlluminated && cap.CapitalLabel.fontSize > 0f)
                    {
                        if (Math.Abs(cap.LowerLabel.fontSize - cap.CapitalLabel.fontSize) > 0.01f)
                        {
                            cap.LowerLabel.fontSize = cap.CapitalLabel.fontSize;
                        }
                        if (cap.LowerLabel2 != null && Math.Abs(cap.LowerLabel2.fontSize - cap.CapitalLabel.fontSize) > 0.01f)
                        {
                            cap.LowerLabel2.fontSize = cap.CapitalLabel.fontSize;
                        }
                    }
                }

                // Force active TMP meshes to update FIRST so CapitalLabel.GetBounds() updates
                // CapitularMarginShaper and auto-sized TextLabel (e.g., EndGameSlides) resolves
                // its final effective fontSize BEFORE AlignNonIlluminatedCapitular computes Cap-Top!
                ForceUpdateIfActive(cap.CapitalLabel);
                ForceUpdateIfActive(cap.LowerLabel);
                ForceUpdateIfActive(cap.LowerLabel2);
                ForceUpdateIfActive(cap.TextLabel);

                AlignNonIlluminatedCapitular(cap);
            }
            catch (Exception ex)
            {
                ModLogger.Warn("SyncCapitularLabel warning: " + ex.Message);
            }
        }

        /// <summary>
        /// Locks an illuminated lower/inlay layer (LowerLabel / LowerLabel2) strictly to CapitalLabel's
        /// (x, y) localPosition (preserving its z-depth) and neutralizes any UIAnchor on the lower layer
        /// (e.g., ScriptedInteraction's Capitular2 UIAnchor with runOnlyOnce=true &amp; pixelOffset=(1.5,0))
        /// so the 2-tone crimson inlay never drifts vertically or horizontally from the woodcut frame.
        /// </summary>
        private static void SyncLowerCapitularLayer(Transform capTr, TMP_Text lowerLabel)
        {
            if (capTr == null || lowerLabel == null)
            {
                return;
            }
            UIAnchor anchor = lowerLabel.GetComponent<UIAnchor>();
            if (anchor != null)
            {
                s_SuppressedCapitularAnchorIds.Add(anchor.GetInstanceID());
                s_HasSuppressedCapitularAnchors = true;
                if (anchor.enabled)
                {
                    anchor.enabled = false;
                }
            }
            Transform lowTr = lowerLabel.transform;
            if (lowTr == null || lowTr.parent != capTr.parent)
            {
                return;
            }
            Vector3 lp = lowTr.localPosition;
            if (Math.Abs(lp.x - capTr.localPosition.x) > 0.01f || Math.Abs(lp.y - capTr.localPosition.y) > 0.01f)
            {
                lp.x = capTr.localPosition.x;
                lp.y = capTr.localPosition.y;
                lowTr.localPosition = lp;
            }
        }

        /// <summary>
        /// Aligns non-illuminated drop caps (BeVietnamPro, m_isIlluminated == false) flush with
        /// Line 1's cap-top across all 7 Deadfire UICapitularLabel prefabs (ItemInspect, ItemInspectLarge,
        /// Crafting, EndGameSlides, ScriptedInteraction, CharCreation, TextRoll) at any FontScale,
        /// restores the exact original prefab localPosition when switching back to illuminated
        /// EspinosaNova_VH or EN mode, and always keeps LowerLabel / LowerLabel2 locked to CapitalLabel.
        /// </summary>
        private static void AlignNonIlluminatedCapitular(UICapitularLabel cap)
        {
            if (cap == null || cap.CapitalLabel == null)
            {
                return;
            }
            Transform capTr = cap.CapitalLabel.transform;
            if (capTr == null)
            {
                return;
            }
            Transform txtTr = (cap.TextLabel != null) ? cap.TextLabel.transform : null;
            if (txtTr == null || capTr.parent != txtTr.parent)
            {
                SyncLowerCapitularLayer(capTr, cap.LowerLabel);
                SyncLowerCapitularLayer(capTr, cap.LowerLabel2);
                return;
            }

            int capId = cap.CapitalLabel.GetInstanceID();
            TrackedCapitularPos trackedPos;
            Vector3 origPos;
            if (!s_OriginalCapitularLocalPos.TryGetValue(capId, out trackedPos) || trackedPos == null)
            {
                origPos = capTr.localPosition;
                trackedPos = new TrackedCapitularPos();
                trackedPos.LabelRef = new WeakReference(cap.CapitalLabel);
                trackedPos.OriginalLocalPos = origPos;
                s_OriginalCapitularLocalPos[capId] = trackedPos;
            }
            else
            {
                origPos = trackedPos.OriginalLocalPos;
            }

            TMP_FontAsset capFont = cap.CapitalLabel.font;
            TMP_FontAsset txtFont = cap.TextLabel.font;
            bool alignNonIlluminated =
                ConfigManager.Mode != LocalizationMode.EN &&
                capFont != null &&
                !capFont.IsIlluminated &&
                txtFont != null;

            if (!alignNonIlluminated)
            {
                if (Math.Abs(capTr.localPosition.y - origPos.y) > 0.01f)
                {
                    Vector3 restored = capTr.localPosition;
                    restored.y = origPos.y;
                    capTr.localPosition = restored;
                }
                SyncLowerCapitularLayer(capTr, cap.LowerLabel);
                SyncLowerCapitularLayer(capTr, cap.LowerLabel2);
                return;
            }

            if (cap.TextLabel.fontSize <= 0f || cap.CapitalLabel.fontSize <= 0f)
            {
                SyncLowerCapitularLayer(capTr, cap.LowerLabel);
                SyncLowerCapitularLayer(capTr, cap.LowerLabel2);
                return;
            }

            FaceInfo txtFi = txtFont.fontInfo;
            FaceInfo capFi = capFont.fontInfo;
            if (txtFi == null || capFi == null || txtFi.PointSize <= 0f || capFi.PointSize <= 0f)
            {
                SyncLowerCapitularLayer(capTr, cap.LowerLabel);
                SyncLowerCapitularLayer(capTr, cap.LowerLabel2);
                return;
            }

            float txtScale = cap.TextLabel.fontSize / txtFi.PointSize;
            float capScale = cap.CapitalLabel.fontSize / capFi.PointSize;
            float txtCapTop = txtTr.localPosition.y - (txtFi.Ascender - txtFi.CapHeight) * txtScale;
            float desiredCapY = txtCapTop + (capFi.Ascender - capFi.CapHeight) * capScale;

            if (Math.Abs(capTr.localPosition.y - desiredCapY) > 0.01f)
            {
                Vector3 adjusted = capTr.localPosition;
                adjusted.y = desiredCapY;
                capTr.localPosition = adjusted;
            }
            SyncLowerCapitularLayer(capTr, cap.LowerLabel);
            SyncLowerCapitularLayer(capTr, cap.LowerLabel2);
        }

        public static void RefreshAllCapitularLabels()
        {
            try
            {
                UICapitularLabel[] caps = Resources.FindObjectsOfTypeAll<UICapitularLabel>();
                for (int i = 0; i < caps.Length; i++)
                {
                    UICapitularLabel cap = caps[i];
                    if (!IsLoadedSceneObject(cap))
                    {
                        continue;
                    }
                    try
                    {
                        SyncCapitularLabel(cap);
                    }
                    catch (Exception ex)
                    {
                        ModLogger.Warn("RefreshAllCapitularLabels item warning: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshAllCapitularLabels warning: " + ex.Message);
            }
        }

        private static void ForceUpdateIfActive(TMP_Text lbl)
        {
            if (CanSafelyForceMeshUpdate(lbl))
            {
                lbl.ForceMeshUpdate();
            }
        }

        // =====================================================================
        // OverlayUI Native Dynamic Font Bundle Loader (BeVietnamPro/fonts.bundle)
        // Strictly loads ONCE via AssetBundle.LoadFromFile() — ZERO new Font(path)!
        // =====================================================================

        public static void EnsureOverlayFontsLoaded()
        {
            if (s_OverlayBundleAttempted)
            {
                return;
            }
            s_OverlayBundleAttempted = true;

            try
            {
                if (string.IsNullOrEmpty(s_FontsRootDir))
                {
                    return;
                }
                string bundlePath = Path.Combine(Path.Combine(s_FontsRootDir, ConfigManager.PackIdBeVietnamPro), "fonts.bundle");
                if (!File.Exists(bundlePath))
                {
                    ModLogger.Warn("OverlayUI fonts.bundle not found at " + bundlePath);
                    return;
                }

                s_OverlayBundle = AssetBundle.LoadFromFile(bundlePath);
                if (s_OverlayBundle == null)
                {
                    ModLogger.Error("AssetBundle.LoadFromFile returned null for " + bundlePath);
                    return;
                }
                s_OverlayBundle.hideFlags = HideFlags.DontUnloadUnusedAsset;

                Font reg = LoadAndPinOverlayFont(s_OverlayBundle, "assets/poe2viethoa/fonts/bevietnampro/regular.ttf");
                Font bold = LoadAndPinOverlayFont(s_OverlayBundle, "assets/poe2viethoa/fonts/bevietnampro/bold.ttf");
                if (bold == null)
                {
                    bold = LoadAndPinOverlayFont(s_OverlayBundle, "assets/poe2viethoa/fonts/bevietnampro/semibold.ttf");
                }

                s_OverlayRegularFont = reg;
                s_OverlayBoldFont = bold != null ? bold : reg;
                ModLogger.Info(string.Format(
                    "OverlayUI fonts.bundle loaded cleanly (Regular={0}, Bold={1}).",
                    s_OverlayRegularFont != null ? s_OverlayRegularFont.name : "null",
                    s_OverlayBoldFont != null ? s_OverlayBoldFont.name : "null"));
            }
            catch (Exception ex)
            {
                ModLogger.Error("EnsureOverlayFontsLoaded failed: " + ex);
            }
        }

        private static Font LoadAndPinOverlayFont(AssetBundle bundle, string assetPath)
        {
            if (bundle == null || string.IsNullOrEmpty(assetPath))
            {
                return null;
            }
            Font f = bundle.LoadAsset<Font>(assetPath);
            if (f == null)
            {
                return null;
            }
            f.hideFlags = HideFlags.DontUnloadUnusedAsset;
            if (f.material != null)
            {
                f.material.hideFlags = HideFlags.DontUnloadUnusedAsset;
                if (f.material.mainTexture != null)
                {
                    f.material.mainTexture.hideFlags = HideFlags.DontUnloadUnusedAsset;
                }
            }
            return IsUsableDynamicFont(f) ? f : null;
        }

        public static bool IsUsableDynamicFont(Font font)
        {
            if (font == null || !font.dynamic)
            {
                return false;
            }
            try
            {
                if (!font.HasCharacter('Đ'))
                {
                    return false;
                }
                font.RequestCharactersInTexture("AĐđệ", 24, FontStyle.Normal);
                if (font.material == null || font.material.mainTexture == null)
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static Font GetOverlayFont()
        {
            EnsureOverlayFontsLoaded();
            return s_OverlayRegularFont;
        }

        public static Font GetOverlayBoldFont()
        {
            EnsureOverlayFontsLoaded();
            return s_OverlayBoldFont;
        }

        // =====================================================================
        // Harmony Patches
        // =====================================================================

        /// <summary>
        /// Postfix on Game.UI.UIDynamicFontManager.GetFontClass(TMP_FontAsset):
        /// Fixes Deadfire's pointer-equality check when LoadFontAsset() swaps a label's font
        /// before UIDynamicFontSize.SetFont() runs (or when a label uses a globalprefabs.unity3d clone),
        /// preventing Titling/CapitularIV/Rotunda/Berkshire/Arial/BoldItalic labels from falling back to Regular.
        /// </summary>
        [HarmonyPatch(typeof(UIDynamicFontManager), "GetFontClass", new Type[] { typeof(TMP_FontAsset) })]
        private static class Patch_UIDynamicFontManager_GetFontClass
        {
            private static void Postfix(TMP_FontAsset font, ref UIDynamicFontManager.FontClass __result)
            {
                if (__result != UIDynamicFontManager.FontClass.None || font == null)
                {
                    return;
                }
                UIDynamicFontManager.FontClass mapped = MapFontToFontClass(font);
                if (mapped != UIDynamicFontManager.FontClass.None)
                {
                    __result = mapped;
                }
            }
        }

        /// <summary>
        /// Postfix on Game.UI.UIDynamicFontManager.GetBaseFont(FontClass):
        /// NEVER mutates UIDynamicFontManager.Tmp* fields (which GetFontClass compares by pointer).
        /// Instead remaps the returned TMP_FontAsset to the active Vietnamese TMP SDF clone.
        /// </summary>
        [HarmonyPatch(typeof(UIDynamicFontManager), "GetBaseFont", new Type[] { typeof(UIDynamicFontManager.FontClass) })]
        private static class Patch_UIDynamicFontManager_GetBaseFont
        {
            private static void Postfix(UIDynamicFontManager.FontClass font, ref TMP_FontAsset __result)
            {
                if (__result == null || font == UIDynamicFontManager.FontClass.EspinosaOrnaments)
                {
                    return;
                }
                RegisterVanillaFont(__result);

                if (ConfigManager.Mode == LocalizationMode.EN)
                {
                    return;
                }

                string canonical = NormalizeFontName(__result.name);
                if (string.IsNullOrEmpty(canonical))
                {
                    return;
                }

                TMP_FontAsset replacement = GetOrLoadPackFont(ConfigManager.Font, canonical, __result);
                if (replacement != null)
                {
                    __result = replacement;
                }
            }
        }

        /// <summary>
        /// Postfix on Game.UI.UIDynamicFontSize.SetFont():
        /// Applies per-pack FontScale slider cleanly on top of vanilla's Size * GameState.Option.FontScale,
        /// and keeps non-illuminated BeVietnamPro drop-cap alignment synchronized whenever SetFont() runs
        /// (OnyxEnable/OnyxStart, game Options FontSize slider, mod FontScale slider, or live EN/font toggle).
        /// </summary>
        [HarmonyPatch(typeof(UIDynamicFontSize), "SetFont", new Type[0])]
        private static class Patch_UIDynamicFontSize_SetFont
        {
            private static void Postfix(UIDynamicFontSize __instance)
            {
                if (__instance == null)
                {
                    return;
                }

                TMP_Text lbl = (s_UdfLabelField != null) ? (s_UdfLabelField.GetValue(__instance) as TMP_Text) : null;

                if (lbl != null && __instance.AllowScaling && ConfigManager.Mode != LocalizationMode.EN)
                {
                    float modScale = ConfigManager.GetScaleForFont(ConfigManager.Font);
                    if (Math.Abs(modScale - 1.0f) >= 0.001f)
                    {
                        lbl.fontSize = lbl.fontSize * modScale;
                        lbl.fontSizeMax = lbl.fontSizeMax * modScale;
                        if (lbl.enableAutoSizing && lbl.fontSizeMin > lbl.fontSizeMax && lbl.fontSizeMax > 0f)
                        {
                            lbl.fontSizeMin = lbl.fontSizeMax;
                        }
                    }
                }

                if (__instance.Class == UIDynamicFontManager.FontClass.EspinosaCapitularIV ||
                    __instance.GetComponent<CapitularMarginShaper>() != null)
                {
                    UICapitularLabel parentCap = __instance.GetComponentInParent<UICapitularLabel>();
                    if (parentCap != null)
                    {
                        if (lbl != null && lbl.enableAutoSizing && CanSafelyForceMeshUpdate(lbl))
                        {
                            lbl.ForceMeshUpdate();
                        }
                        AlignNonIlluminatedCapitular(parentCap);
                    }
                }
            }
        }

        /// <summary>
        /// Prefix + Postfix on TMPro.TextMeshPro.LoadFontAsset():
        /// Catches ALL TextMeshPro components (including globalprefabs.unity3d clones and 21+ standalone
        /// labels without UIDynamicFontSize) while preserving custom preset materials and shaders.
        /// </summary>
        [HarmonyPatch(typeof(TextMeshPro), "LoadFontAsset", new Type[0])]
        private static class Patch_TextMeshPro_LoadFontAsset
        {
            private static void Prefix(TextMeshPro __instance, out PresetRestoreState __state)
            {
                Material curMat = null;
                if (__instance != null)
                {
                    Renderer r = (s_TmpRendererField != null)
                        ? (s_TmpRendererField.GetValue(__instance) as Renderer)
                        : __instance.renderer;
                    if (r != null)
                    {
                        curMat = r.sharedMaterial;
                    }
                    if (curMat == null && s_TmpSharedMaterialField != null)
                    {
                        curMat = s_TmpSharedMaterialField.GetValue(__instance) as Material;
                    }
                }
                __state = PrepareLabelBeforeLoadFontAsset(__instance, curMat);
            }

            private static void Postfix(TextMeshPro __instance, PresetRestoreState __state)
            {
                ApplyPresetAfterLoadFontAsset(__instance, __state);
            }
        }

        /// <summary>
        /// Prefix + Postfix on TMPro.TextMeshProUGUI.LoadFontAsset():
        /// Preserves preset materials & canvas masking on UGUI TMP labels.
        /// </summary>
        [HarmonyPatch(typeof(TextMeshProUGUI), "LoadFontAsset", new Type[0])]
        private static class Patch_TextMeshProUGUI_LoadFontAsset
        {
            private static void Prefix(TextMeshProUGUI __instance, out PresetRestoreState __state)
            {
                Material curMat = null;
                if (__instance != null)
                {
                    if (s_TmpSharedMaterialField != null)
                    {
                        curMat = s_TmpSharedMaterialField.GetValue(__instance) as Material;
                    }
                    if (curMat == null && s_TmpUguiBaseMaterialField != null)
                    {
                        curMat = s_TmpUguiBaseMaterialField.GetValue(__instance) as Material;
                    }
                }
                __state = PrepareLabelBeforeLoadFontAsset(__instance, curMat);
            }

            private static void Postfix(TextMeshProUGUI __instance, PresetRestoreState __state)
            {
                ApplyPresetAfterLoadFontAsset(__instance, __state);
            }
        }

        /// <summary>
        /// Prefix + Postfix + Finalizer on Game.UI.UICapitularLabel.set_text(string):
        /// Fixes vanilla's two-way live font-toggle bug where switching BeVietnamPro -> EspinosaNova_VH
        /// got stuck on stale LowerLabel.textInfo.characterCount == 0, aligns non-illuminated
        /// BeVietnamPro drop caps flush with Line 1's cap-top, and suppresses duplicate RefreshLabels sync.
        /// </summary>
        [HarmonyPatch(typeof(UICapitularLabel), "set_text", new Type[] { typeof(string) })]
        private static class Patch_UICapitularLabel_set_text
        {
            private static void Prefix()
            {
                s_CapitularSetTextDepth++;
            }

            private static void Postfix(UICapitularLabel __instance, string value)
            {
                SyncCapitularLabel(__instance);
            }

            private static Exception Finalizer(Exception __exception)
            {
                if (s_CapitularSetTextDepth > 0)
                {
                    s_CapitularSetTextDepth--;
                }
                return __exception;
            }
        }

        /// <summary>
        /// Postfix on Game.UI.UICapitularLabel.RefreshLabels():
        /// Keeps non-illuminated BeVietnamPro drop-cap alignment and 2-tone LowerLabel lock
        /// synchronized whenever FontScale, Language, or Preset changes live outside set_text().
        /// </summary>
        [HarmonyPatch(typeof(UICapitularLabel), "RefreshLabels", new Type[0])]
        private static class Patch_UICapitularLabel_RefreshLabels
        {
            private static void Postfix(UICapitularLabel __instance)
            {
                if (s_CapitularSetTextDepth == 0)
                {
                    SyncCapitularLabel(__instance);
                }
            }
        }

        /// <summary>
        /// Prefix on UIAnchor.Reposition():
        /// O(1) guard preventing suppressed rogue UIAnchors on UICapitularLabel.LowerLabel/LowerLabel2
        /// (specifically ScriptedInteraction's Capitular2 anchor) from shifting the crimson inlay layer
        /// to a stale BeVietnamPro or accented-glyph bounding-box offset before self-destructing.
        /// </summary>
        [HarmonyPatch(typeof(UIAnchor), "Reposition", new Type[0])]
        private static class Patch_UIAnchor_Reposition
        {
            private static bool Prefix(UIAnchor __instance)
            {
                // Single static bool guard FIRST: avoids Unity OnyxBehavior.op_Equality P/Invoke
                // across all 4,600+ UIAnchors in masterui + freeworldmap when no anchor is suppressed!
                if (!s_HasSuppressedCapitularAnchors || object.ReferenceEquals(__instance, null))
                {
                    return true;
                }
                return !s_SuppressedCapitularAnchorIds.Contains(__instance.GetInstanceID());
            }
        }
    }
}
