using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml;
using Game;
using Game.GameData;
using Game.UI;
using HarmonyLib;
using OEIFormats.FlowCharts;
using OEIFormats.FlowCharts.Conversations;
using TMPro;
using UnityEngine;

namespace PoE2VietHoa
{
    internal sealed class TrackedCreditLabel
    {
        public TextMeshPro Label;
        public int Index;
        public string OriginalText;
    }

    public static class LocalizationPatches
    {
        private static readonly FieldInfo s_StmOnLanguageChangedField =
            AccessTools.Field(typeof(StringTableManager), "OnLanguageChanged");
        private static readonly FieldInfo s_GlossaryCachedResultsField =
            AccessTools.Field(typeof(Glossary), "s_cachedResults");
        private static readonly MethodInfo s_GlossaryBuildEntriesMethod =
            AccessTools.Method(typeof(Glossary), "BuildEntries", Type.EmptyTypes);
        private static readonly FieldInfo s_CreditsTextsField =
            AccessTools.Field(typeof(Credits), "m_CreditTexts");
        private static readonly FieldInfo s_ConvActiveFlowChartField =
            AccessTools.Field(typeof(UIConversationManager), "m_activeFlowChart");
        private static readonly FieldInfo s_SiActiveFlowChartField =
            AccessTools.Field(typeof(UIScriptedInteractionManager), "m_activeFlowChart");
        private static readonly FieldInfo s_ShipNameRefreshNeededField =
            AccessTools.Field(typeof(ShipNameTextureGenerator), "m_materialRefreshNeeded");
        private static readonly FieldInfo s_NewsCurrentIndexField =
            AccessTools.Field(typeof(UINewsManager), "m_currentIndex");
        private static readonly FieldInfo s_PackagePopupModelField =
            AccessTools.Field(typeof(UIPackagePopup), "package");
        private static readonly FieldInfo s_PackagePopupTitleField =
            AccessTools.Field(typeof(UIPackagePopup), "NewsTitle");
        private static readonly FieldInfo s_PackagePopupDescField =
            AccessTools.Field(typeof(UIPackagePopup), "NewsDescription");
        private static readonly MethodInfo s_PkgHighlightOnHoverMethod =
            AccessTools.Method(typeof(UIInstalledPackageHighlight), "OnHover", new Type[] { typeof(GameObject), typeof(bool) });
        private static readonly MethodInfo s_NewsSetupStaticMethod =
            AccessTools.Method(typeof(UINewsManager), "SetupStaticNews", Type.EmptyTypes);
        private static readonly MethodInfo s_NewsSelectMethod =
            AccessTools.Method(typeof(UINewsManager), "Select", new Type[] { typeof(int) });

        private static readonly List<TrackedCreditLabel> s_TrackedCredits =
            new List<TrackedCreditLabel>();

        // Generation counter incremented on every live language toggle so inactive/unawakened
        // UIDLCDisplayWindow instances are never touched prematurely (preventing NRE in
        // UIDLCDisplayGridItem.SetInfo before Awake), and instead refresh cleanly on next hover.
        private static int s_DlcUiGeneration;
        private static readonly Dictionary<int, int> s_RefreshedDlcWinGen =
            new Dictionary<int, int>();

        // Tracks active Game.Chatter.GetNodeText calls on the Unity main thread so we can
        // fix Deadfire's vanilla bug where Chatter passes OwnerObject.Gender (NPC gender)
        // instead of StringTableManager.PlayerGender (Watcher gender) for NPC/companion chatter.
        private static int s_ChatterCallDepth;
        private static bool s_StmInitializedFast;

        // Tracks ProductConfiguration.AvailablePackage(PackageModel) construction so that
        // m_overrideTitleString / m_overrideDescriptionString always preserve vanilla English,
        // allowing clean live toggling between VI100 / VI50 / EN without stale cached text.
        private static int s_BypassPackageModelLocalization;

        private const string DlcPackagesTableKey = "custom/dlc_packages";
        private const string NewsArticlesTableKey = "custom/news_articles";

        /// <summary>
        /// Intercepts Game.StringTableManager.GetText(string, int, Gender) in RAM while keeping
        /// StringTableManager.CurrentLanguage untouched on "english" and NEVER mutating
        /// Entry.FemaleText or StringTableManager.FemaleVersionExists (100% English VO untouched).
        /// Third-party override/ mod string IDs not present in poe2_viethoa.pvh fall through cleanly.
        /// </summary>
        [HarmonyPatch(typeof(StringTableManager), "GetText", new Type[] { typeof(string), typeof(int), typeof(Gender) })]
        private static class Patch_StringTableManager_GetText
        {
            private static bool Prefix(string stringTableFilename, int stringID, Gender gender, ref string __result)
            {
                if (ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoadedFast)
                {
                    return true;
                }
                if (string.IsNullOrEmpty(stringTableFilename))
                {
                    return true;
                }
                if (!s_StmInitializedFast)
                {
                    if (!StringTableManager.IsInitialized)
                    {
                        StringTableManager.InitIfPlaymode();
                    }
                    if (StringTableManager.IsInitialized)
                    {
                        s_StmInitializedFast = true;
                    }
                }

                Gender effectiveGender = gender;
                if (s_ChatterCallDepth > 0)
                {
                    string normKey = TranslationStore.GetCachedNormalizedKey(stringTableFilename);
                    // Preserve speaker gender on player voice sets (chatter/00_player/* and
                    // Critical Role Vox Machina DLC player voice sets chatter/00_vox_machina/*);
                    // route all companion/NPC chatter to Watcher's gender (PlayerGender).
                    if (normKey.StartsWith("chatter/", StringComparison.Ordinal) &&
                        !normKey.StartsWith("chatter/00_player", StringComparison.Ordinal) &&
                        !normKey.StartsWith("chatter/00_vox_machina", StringComparison.Ordinal))
                    {
                        effectiveGender = StringTableManager.PlayerGender;
                    }
                }

                // Conditionals.GetGender(Gender) is a verified identity no-op (ldarg.0; ret)
                bool isFemale = (effectiveGender == Gender.Female);
                string translated;
                if (TranslationStore.TryGetText(stringTableFilename, stringID, isFemale, ConfigManager.Mode, out translated))
                {
                    if (StringTableManager.StringDebug)
                    {
                        translated = translated + " <" + Path.GetFileNameWithoutExtension(stringTableFilename) + ": " + stringID + ">";
                    }
                    __result = translated;
                    return false;
                }

                return true;
            }
        }

        /// <summary>
        /// Marks the dynamic scope of Game.Chatter.GetNodeText so Patch_StringTableManager_GetText
        /// fixes the vanilla speaker-gender bug cleanly without duplicating node-ID math or token replacement.
        /// </summary>
        [HarmonyPatch(typeof(Chatter), "GetNodeText", new Type[] { typeof(FlowChartPlayer), typeof(FlowChartNode) })]
        private static class Patch_Chatter_GetNodeText
        {
            private static void Prefix()
            {
                s_ChatterCallDepth++;
            }

            private static Exception Finalizer(Exception __exception)
            {
                if (s_ChatterCallDepth > 0)
                {
                    s_ChatterCallDepth--;
                }
                return __exception;
            }
        }

        /// <summary>
        /// Ensures ProductConfiguration.AvailablePackage(PackageModel) captures authentic raw
        /// English override strings so switching live back to EN never leaks stale Vietnamese.
        /// </summary>
        [HarmonyPatch(typeof(ProductConfiguration.AvailablePackage), MethodType.Constructor, new Type[] { typeof(PackageModel) })]
        private static class Patch_AvailablePackage_Ctor_PackageModel
        {
            private static void Prefix()
            {
                s_BypassPackageModelLocalization++;
            }

            private static Exception Finalizer(Exception __exception)
            {
                if (s_BypassPackageModelLocalization > 0)
                {
                    s_BypassPackageModelLocalization--;
                }
                return __exception;
            }
        }

        /// <summary>
        /// Localizes hardcoded Free DLC & Paid Expansion titles in ProductConfiguration.AvailablePackage
        /// (Main Menu "Free DLC" popup & Savegame "Missing DLC" tooltip) across VI100 / VI50 / EN.
        /// </summary>
        [HarmonyPatch(typeof(ProductConfiguration.AvailablePackage), "GetTitle", new Type[0])]
        private static class Patch_AvailablePackage_GetTitle
        {
            private static bool Prefix(ProductConfiguration.AvailablePackage __instance, ref string __result)
            {
                if (__instance == null || ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = ((int)__instance.GetPackage()) * 2;
                string translated;
                if (TranslationStore.TryGetText(DlcPackagesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Localizes hardcoded Free DLC & Paid Expansion descriptions in ProductConfiguration.AvailablePackage
        /// (note Obsidian's exact vanilla spelling: "GetDestription") across VI100 / VI50 / EN.
        /// </summary>
        [HarmonyPatch(typeof(ProductConfiguration.AvailablePackage), "GetDestription", new Type[0])]
        private static class Patch_AvailablePackage_GetDestription
        {
            private static bool Prefix(ProductConfiguration.AvailablePackage __instance, ref string __result)
            {
                if (__instance == null || ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = ((int)__instance.GetPackage()) * 2 + 1;
                string translated;
                if (TranslationStore.TryGetText(DlcPackagesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Localizes Game.UI.PackageModel.Title (loaded from en_2.xml / NewsArchive.xml) for DLC promo popups.
        /// </summary>
        [HarmonyPatch(typeof(PackageModel), "get_Title", new Type[0])]
        private static class Patch_PackageModel_get_Title
        {
            private static bool Prefix(PackageModel __instance, ref string __result)
            {
                if (__instance == null || s_BypassPackageModelLocalization > 0 ||
                    ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = ((int)__instance.Type) * 2;
                string translated;
                if (TranslationStore.TryGetText(DlcPackagesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Localizes Game.UI.PackageModel.Desc (loaded from en_2.xml / NewsArchive.xml) for DLC promo popups.
        /// </summary>
        [HarmonyPatch(typeof(PackageModel), "get_Desc", new Type[0])]
        private static class Patch_PackageModel_get_Desc
        {
            private static bool Prefix(PackageModel __instance, ref string __result)
            {
                if (__instance == null || s_BypassPackageModelLocalization > 0 ||
                    ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = ((int)__instance.Type) * 2 + 1;
                string translated;
                if (TranslationStore.TryGetText(DlcPackagesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Localizes Main Menu News carousel & static promo titles loaded from en_2.xml / NewsArchive.xml.
        /// </summary>
        [HarmonyPatch(typeof(NewsModel), "get_Title", new Type[0])]
        private static class Patch_NewsModel_get_Title
        {
            private static bool Prefix(NewsModel __instance, ref string __result)
            {
                if (__instance == null || ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = __instance.ID * 2;
                string translated;
                if (TranslationStore.TryGetText(NewsArticlesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Localizes Main Menu News carousel descriptions loaded from en_2.xml / NewsArchive.xml.
        /// </summary>
        [HarmonyPatch(typeof(NewsModel), "get_Desc", new Type[0])]
        private static class Patch_NewsModel_get_Desc
        {
            private static bool Prefix(NewsModel __instance, ref string __result)
            {
                if (__instance == null || ConfigManager.Mode == LocalizationMode.EN || !TranslationStore.IsLoaded)
                {
                    return true;
                }
                int id = __instance.ID * 2 + 1;
                string translated;
                if (TranslationStore.TryGetText(NewsArticlesTableKey, id, false, ConfigManager.Mode, out translated))
                {
                    __result = translated;
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// Records the current localization generation whenever UIDLCDisplayWindow populates itself
        /// (including first-hover Awake() -> OnAvailablePackagesChanged()), preventing redundant work.
        /// </summary>
        [HarmonyPatch(typeof(UIDLCDisplayWindow), "OnAvailablePackagesChanged", new Type[0])]
        private static class Patch_UIDLCDisplayWindow_OnAvailablePackagesChanged
        {
            private static void Postfix(UIDLCDisplayWindow __instance)
            {
                if (__instance != null)
                {
                    s_RefreshedDlcWinGen[__instance.GetInstanceID()] = s_DlcUiGeneration;
                }
            }
        }

        /// <summary>
        /// Refreshes a previously-awakened Free DLC tooltip window on hover if the user toggled
        /// VI100 / VI50 / EN while the tooltip was hidden (UIDLCDisplayWindow has no OnEnable).
        /// Safe because ShowObjectOnHover.SetActive(true) has already run before this Postfix.
        /// </summary>
        [HarmonyPatch(typeof(UIInstalledPackageHighlight), "OnHover", new Type[] { typeof(GameObject), typeof(bool) })]
        private static class Patch_UIInstalledPackageHighlight_OnHover
        {
            private static void Postfix(UIInstalledPackageHighlight __instance, bool over)
            {
                if (!over || __instance == null || __instance.ShowObjectOnHover == null)
                {
                    return;
                }
                if (!__instance.ShowObjectOnHover.activeInHierarchy)
                {
                    return;
                }
                UIDLCDisplayWindow win = __instance.ShowObjectOnHover.GetComponent<UIDLCDisplayWindow>();
                if (win == null || win.DLCItemGrid == null)
                {
                    return;
                }
                int winId = win.GetInstanceID();
                int gen;
                if (!s_RefreshedDlcWinGen.TryGetValue(winId, out gen) || gen != s_DlcUiGeneration)
                {
                    RefreshActiveDlcWindow(win);
                }
            }
        }

        private static void RefreshActiveDlcWindow(UIDLCDisplayWindow win)
        {
            if (win == null || win.gameObject == null || !win.gameObject.activeInHierarchy || win.DLCItemGrid == null)
            {
                return;
            }
            s_RefreshedDlcWinGen[win.GetInstanceID()] = s_DlcUiGeneration;
            win.DLCItemGrid.SetDLCs(ProductConfiguration.AvailablePackages);
            // Mirror vanilla UIDLCDisplayWindow.OnAvailablePackagesChanged() so BackgroundStretch
            // recalculates popup height for the newly wrapped VI100 / VI50 / EN descriptions.
            win.gameObject.SetActive(false);
            win.gameObject.SetActive(true);
        }

        /// <summary>
        /// Wraps Game.UI.Credits.LoadCredits() coroutine so that immediately after all credit
        /// TextMeshPro labels are instantiated, we bind every <localized_text> role header in order
        /// without touching any staff <text> name blocks.
        /// </summary>
        [HarmonyPatch(typeof(Credits), "LoadCredits", new Type[0])]
        private static class Patch_Credits_LoadCredits
        {
            private static void Postfix(Credits __instance, ref IEnumerator __result)
            {
                if (__instance == null || __result == null)
                {
                    return;
                }
                __result = WrapLoadCredits(__instance, __result);
            }
        }

        private static IEnumerator WrapLoadCredits(Credits instance, IEnumerator inner)
        {
            while (inner.MoveNext())
            {
                yield return inner.Current;
            }

            try
            {
                BindAndTranslateCredits(instance);
            }
            catch (Exception ex)
            {
                ModLogger.Error("Credits.LoadCredits post-coroutine binding failed: " + ex);
            }
        }

        private static void BindAndTranslateCredits(Credits instance)
        {
            if (instance == null || s_CreditsTextsField == null)
            {
                return;
            }

            List<TextMeshPro> creditTexts = s_CreditsTextsField.GetValue(instance) as List<TextMeshPro>;
            if (creditTexts == null || creditTexts.Count == 0)
            {
                return;
            }

            UnityEngine.Object creditsObj = ResourceManager.LoadAsset(
                "assets/design/ui/credits",
                AssetBundleHint.GUI,
                false,
                RootObjectContainer.ContainerType.LocalScene
            );
            if (creditsObj == null)
            {
                ModLogger.Warn("BindAndTranslateCredits: ResourceManager.LoadAsset('assets/design/ui/credits') returned null.");
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.LoadXml(creditsObj.ToString());
            if (doc.DocumentElement == null)
            {
                return;
            }

            s_TrackedCredits.Clear();
            int locIdx = 0;
            int simTextIdx = 0;
            string lastNodeType = string.Empty;
            XmlNodeList children = doc.DocumentElement.ChildNodes;
            for (int i = 0; i < children.Count; i++)
            {
                XmlNode node = children[i];
                if (node == null)
                {
                    continue;
                }
                string nName = node.Name;
                if (string.Equals(nName, "localized_text", StringComparison.Ordinal))
                {
                    string expected = string.Empty;
                    for (int c = 0; c < node.ChildNodes.Count; c++)
                    {
                        expected = node.ChildNodes[c].InnerText;
                    }

                    TextMeshPro matched = null;
                    if (simTextIdx < creditTexts.Count && creditTexts[simTextIdx] != null &&
                        string.Equals(creditTexts[simTextIdx].text, expected, StringComparison.Ordinal))
                    {
                        matched = creditTexts[simTextIdx];
                    }
                    else
                    {
                        for (int j = simTextIdx; j < creditTexts.Count; j++)
                        {
                            if (creditTexts[j] != null &&
                                string.Equals(creditTexts[j].text, expected, StringComparison.Ordinal))
                            {
                                matched = creditTexts[j];
                                simTextIdx = j;
                                break;
                            }
                        }
                    }

                    if (matched != null)
                    {
                        TrackedCreditLabel binding = new TrackedCreditLabel();
                        binding.Label = matched;
                        binding.Index = locIdx;
                        binding.OriginalText = expected;
                        s_TrackedCredits.Add(binding);
                        simTextIdx++;
                    }
                    locIdx++;
                }
                else if (string.Equals(nName, "text", StringComparison.Ordinal))
                {
                    if (!string.Equals(lastNodeType, "text", StringComparison.Ordinal) || simTextIdx == 0)
                    {
                        simTextIdx++;
                    }
                }
                lastNodeType = nName;
            }

            ApplyCreditTranslations();
            ModLogger.Info("Credits.LoadCredits bound " + s_TrackedCredits.Count + "/" + locIdx + " localized_text headers.");
        }

        private static void ApplyCreditTranslations()
        {
            LocalizationMode mode = ConfigManager.Mode;
            for (int i = s_TrackedCredits.Count - 1; i >= 0; i--)
            {
                TrackedCreditLabel item = s_TrackedCredits[i];
                if (item == null || item.Label == null)
                {
                    s_TrackedCredits.RemoveAt(i);
                    continue;
                }

                string desired = item.OriginalText;
                if (mode != LocalizationMode.EN)
                {
                    string translated;
                    if (TranslationStore.TryGetCredit(item.Index, mode, out translated))
                    {
                        desired = translated;
                    }
                }

                if (!string.Equals(item.Label.text, desired, StringComparison.Ordinal))
                {
                    item.Label.text = desired;
                    if (FontManager.CanSafelyForceMeshUpdate(item.Label))
                    {
                        item.Label.ForceMeshUpdate();
                    }
                }
            }
        }

        /// <summary>
        /// Safely invokes all StringTableManager.OnLanguageChanged subscribers (Glossary,
        /// ShipNameTextureGenerator, UIAbilityBar, UINewsManager, WorldMapSceneIcon, etc.)
        /// using the untouched CurrentLanguage ("english"), refreshes tracked Credits, and
        /// synchronizes UICapitularLabel instances.
        /// </summary>
        public static void RefreshLiveLocalization()
        {
            try
            {
                bool glossaryRefreshed = false;

                if (s_StmOnLanguageChangedField != null && StringTableManager.CurrentLanguage != null)
                {
                    Delegate del = s_StmOnLanguageChangedField.GetValue(null) as Delegate;
                    if (del != null)
                    {
                        Delegate[] list = del.GetInvocationList();
                        for (int i = 0; i < list.Length; i++)
                        {
                            try
                            {
                                list[i].DynamicInvoke(new object[] { StringTableManager.CurrentLanguage });
                                if (list[i].Target is Glossary ||
                                    (list[i].Method != null && list[i].Method.DeclaringType == typeof(Glossary)))
                                {
                                    glossaryRefreshed = true;
                                }
                            }
                            catch (Exception ex)
                            {
                                ModLogger.Warn("OnLanguageChanged subscriber warning: " + ex.Message);
                            }
                        }
                    }
                }

                if (!glossaryRefreshed)
                {
                    try
                    {
                        if (s_GlossaryCachedResultsField != null)
                        {
                            IDictionary cache = s_GlossaryCachedResultsField.GetValue(null) as IDictionary;
                            if (cache != null)
                            {
                                cache.Clear();
                            }
                        }
                        if (s_GlossaryBuildEntriesMethod != null)
                        {
                            s_GlossaryBuildEntriesMethod.Invoke(null, null);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModLogger.Warn("Glossary refresh invoke warning: " + ex.Message);
                    }
                }

                RefreshActiveConversations();
                RefreshDlcAndNewsUI();
                ApplyCreditTranslations();
                FontManager.RefreshAllCapitularLabels();
            }
            catch (Exception ex)
            {
                ModLogger.Error("RefreshLiveLocalization failed: " + ex);
            }
        }

        /// <summary>
        /// Immediately refreshes visible Main Menu Free DLC popup windows, hovered PackageNugget
        /// labels, visible UIPackagePopup modal, and Main Menu News carousel / static promo tiles
        /// when toggling VI100 / VI50 / EN live. Inactive/unawakened UIDLCDisplayWindow instances
        /// are intentionally deferred until hover (avoiding NRE in UIDLCDisplayGridItem.SetInfo).
        /// </summary>
        private static void RefreshDlcAndNewsUI()
        {
            s_DlcUiGeneration++;

            try
            {
                UIDLCDisplayWindow[] windows = Resources.FindObjectsOfTypeAll<UIDLCDisplayWindow>();
                for (int i = 0; i < windows.Length; i++)
                {
                    UIDLCDisplayWindow win = windows[i];
                    if (FontManager.IsLoadedSceneObject(win) && win.gameObject.activeInHierarchy)
                    {
                        RefreshActiveDlcWindow(win);
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshDlcAndNewsUI(DLCWindow) warning: " + ex.Message);
            }

            try
            {
                if (s_PkgHighlightOnHoverMethod != null)
                {
                    UIInstalledPackageHighlight[] highlights = Resources.FindObjectsOfTypeAll<UIInstalledPackageHighlight>();
                    for (int i = 0; i < highlights.Length; i++)
                    {
                        UIInstalledPackageHighlight h = highlights[i];
                        if (FontManager.IsLoadedSceneObject(h) &&
                            h.gameObject.activeInHierarchy && h.HoverLabel != null && h.HoverLabel.enabled)
                        {
                            s_PkgHighlightOnHoverMethod.Invoke(h, new object[] { h.gameObject, true });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshDlcAndNewsUI(PackageHighlight) warning: " + ex.Message);
            }

            try
            {
                UIPackagePopup popup = UIPackagePopup.Instance;
                if (popup != null && popup.IsVisible && s_PackagePopupModelField != null)
                {
                    PackageModel pkg = s_PackagePopupModelField.GetValue(popup) as PackageModel;
                    if (pkg != null)
                    {
                        TextMeshPro titleLbl = (s_PackagePopupTitleField != null)
                            ? (s_PackagePopupTitleField.GetValue(popup) as TextMeshPro)
                            : null;
                        if (titleLbl != null)
                        {
                            titleLbl.text = pkg.Title;
                            if (FontManager.CanSafelyForceMeshUpdate(titleLbl))
                            {
                                titleLbl.ForceMeshUpdate();
                            }
                        }
                        TextMeshPro descLbl = (s_PackagePopupDescField != null)
                            ? (s_PackagePopupDescField.GetValue(popup) as TextMeshPro)
                            : null;
                        if (descLbl != null)
                        {
                            descLbl.text = pkg.Desc;
                            if (FontManager.CanSafelyForceMeshUpdate(descLbl))
                            {
                                descLbl.ForceMeshUpdate();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshDlcAndNewsUI(PackagePopup) warning: " + ex.Message);
            }

            try
            {
                UINewsManager nm = UINewsManager.Instance;
                if (FontManager.IsLoadedSceneObject(nm))
                {
                    if (s_NewsSetupStaticMethod != null)
                    {
                        s_NewsSetupStaticMethod.Invoke(nm, null);
                    }
                    if (s_NewsSelectMethod != null && s_NewsCurrentIndexField != null)
                    {
                        object idxObj = s_NewsCurrentIndexField.GetValue(nm);
                        int curIdx = (idxObj is int) ? (int)idxObj : 0;
                        s_NewsSelectMethod.Invoke(nm, new object[] { curIdx });
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshDlcAndNewsUI(News) warning: " + ex.Message);
            }
        }

        /// <summary>
        /// Immediately re-renders active Conversation or Scripted Interaction text & responses
        /// when the user toggles VI100 / VI50 / EN live (neither manager subscribes to OnLanguageChanged).
        /// </summary>
        private static void RefreshActiveConversations()
        {
            try
            {
                UIConversationManager conv = UIConversationManager.Instance;
                if (conv != null && conv.WindowActive() && s_ConvActiveFlowChartField != null)
                {
                    FlowChartPlayer fcp = s_ConvActiveFlowChartField.GetValue(conv) as FlowChartPlayer;
                    if (fcp != null)
                    {
                        conv.RefreshPlayerResponses();
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshActiveConversations(Conversation) warning: " + ex.Message);
            }

            try
            {
                UIScriptedInteractionManager si = UIScriptedInteractionManager.Instance;
                if (si != null && si.WindowActive() && s_SiActiveFlowChartField != null)
                {
                    FlowChartPlayer fcp = s_SiActiveFlowChartField.GetValue(si) as FlowChartPlayer;
                    if (fcp != null)
                    {
                        FlowChartNode curNode = fcp.GetCurrentNode();
                        if (curNode != null && !(curNode is PlayerResponseNode))
                        {
                            bool doNotClear = false;
                            if (curNode.ClassExtender != null)
                            {
                                string prop = curNode.ClassExtender.GetExtendedPropertyValue("DoNotClearText");
                                doNotClear = string.Equals(prop, "true", StringComparison.OrdinalIgnoreCase);
                            }
                            if (!doNotClear && si.CapitularLabel != null)
                            {
                                string rebuilt = si.BuildTextForActiveNode(false, true);
                                si.CapitularLabel.text = rebuilt;
                            }
                            if (si.Responses != null)
                            {
                                si.Responses.Set(fcp);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshActiveConversations(ScriptedInteraction) warning: " + ex.Message);
            }
        }

        /// <summary>
        /// Marks all ShipNameTextureGenerator instances so their distressed _FaceTex overlay
        /// re-binds cleanly onto the newly active font pack's BerkshireSwash ShipName material.
        /// </summary>
        public static void RefreshShipNameGenerators()
        {
            if (s_ShipNameRefreshNeededField == null)
            {
                return;
            }
            try
            {
                ShipNameTextureGenerator[] gens = Resources.FindObjectsOfTypeAll<ShipNameTextureGenerator>();
                for (int i = 0; i < gens.Length; i++)
                {
                    ShipNameTextureGenerator g = gens[i];
                    if (FontManager.IsLoadedSceneObject(g))
                    {
                        s_ShipNameRefreshNeededField.SetValue(g, true);
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("RefreshShipNameGenerators warning: " + ex.Message);
            }
        }
    }
}
