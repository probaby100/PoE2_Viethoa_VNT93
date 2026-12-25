using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

[assembly: AssemblyTitle("PoE2VietHoa")]
[assembly: AssemblyDescription("Pillars of Eternity II: Deadfire v5.1.0.266319 Vietnamese Localization RAM Mod (Unity 2019.4 Mono)")]
[assembly: AssemblyProduct("PoE2VietHoa")]
[assembly: AssemblyCopyright("Dich boi AI - Hieu chinh boi VNT93 (MIT License / Free Localization)")]
[assembly: AssemblyVersion("1.0.7.0")]
[assembly: AssemblyFileVersion("1.0.7.0")]

namespace Doorstop
{
    /// <summary>
    /// UnityDoorstop v4.x entrypoint. Keeps signature and body free of UnityEngine/Assembly-CSharp
    /// type references so Mono can JIT and execute Start() safely before game assemblies load.
    /// </summary>
    public static class Entrypoint
    {
        private static bool s_Started;

        public static void Start()
        {
            if (s_Started)
            {
                return;
            }
            s_Started = true;

            try
            {
                PoE2VietHoa.ModEntry.BootstrapFromDoorstop();
            }
            catch (Exception ex)
            {
                PoE2VietHoa.ModLogger.Error("Doorstop.Entrypoint.Start failed: " + ex);
            }
        }
    }
}

namespace PoE2VietHoa
{
    public static class ModLogger
    {
        private static readonly object s_Lock = new object();
        private static string s_LogPath;
        private static StreamWriter s_Writer;
        private static bool s_Initialized;
        private static bool s_ExitHooked;

        public static void Init(string modDir)
        {
            lock (s_Lock)
            {
                try
                {
                    CloseWriterLocked();
                    if (!Directory.Exists(modDir))
                    {
                        Directory.CreateDirectory(modDir);
                    }
                    s_LogPath = Path.Combine(modDir, "poe2_viethoa.log");
                    FileStream fs = new FileStream(s_LogPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);
                    s_Writer = new StreamWriter(fs, new UTF8Encoding(false), 8192);
                    s_Writer.Write(
                        "================================================================\r\n" +
                        "PoE2VietHoa v1.0.7 — Pillars of Eternity II: Deadfire Vietnamese Mod\r\n" +
                        "Session Start (UTC): " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n" +
                        "Mod Directory: " + modDir + "\r\n" +
                        "================================================================\r\n"
                    );
                    s_Writer.Flush();
                    s_Initialized = true;

                    if (!s_ExitHooked)
                    {
                        s_ExitHooked = true;
                        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;
                    }
                }
                catch
                {
                    s_Initialized = false;
                }
            }
        }

        private static void OnProcessExit(object sender, EventArgs e)
        {
            lock (s_Lock)
            {
                CloseWriterLocked();
            }
        }

        private static void CloseWriterLocked()
        {
            if (s_Writer != null)
            {
                try
                {
                    s_Writer.Flush();
                    s_Writer.Dispose();
                }
                catch
                {
                }
                s_Writer = null;
            }
        }

        public static void Info(string message)
        {
            WriteLine("INFO", message);
        }

        public static void Warn(string message)
        {
            WriteLine("WARN", message);
        }

        public static void Error(string message)
        {
            WriteLine("ERROR", message);
        }

        private static void WriteLine(string level, string message)
        {
            lock (s_Lock)
            {
                if (!s_Initialized || s_Writer == null)
                {
                    return;
                }
                try
                {
                    s_Writer.Write("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] [" + level + "] " + message + "\r\n");
                    s_Writer.Flush();
                }
                catch
                {
                }
            }
        }
    }

    /// <summary>
    /// Early pure-.NET stage called from Doorstop.Entrypoint.Start().
    /// Registers AssemblyResolve (to locate 0Harmony.dll in PoE2VietHoa/) and waits for Assembly-CSharp.
    /// </summary>
    public static class ModEntry
    {
        public static string ModDirectory { get; private set; }
        public static string GameDirectory { get; private set; }
        public static string ManagedDirectory { get; private set; }

        private static bool s_HookedRuntime;

        public static void BootstrapFromDoorstop()
        {
            string asmPath = typeof(ModEntry).Assembly.Location;
            ModDirectory = !string.IsNullOrEmpty(asmPath)
                ? Path.GetDirectoryName(asmPath)
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PoE2VietHoa");

            DirectoryInfo parent = Directory.GetParent(ModDirectory);
            GameDirectory = parent != null ? parent.FullName : AppDomain.CurrentDomain.BaseDirectory;
            ManagedDirectory = Path.Combine(Path.Combine(GameDirectory, "PillarsOfEternityII_Data"), "Managed");

            ModLogger.Init(ModDirectory);
            ModLogger.Info("Doorstop bootstrap starting. GameDir=" + GameDirectory);

            AppDomain.CurrentDomain.AssemblyResolve += OnAssemblyResolve;
            AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;

            Assembly[] loaded = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < loaded.Length; i++)
            {
                AssemblyName an = loaded[i].GetName();
                if (an != null && string.Equals(an.Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase))
                {
                    TriggerRuntimeInit();
                    break;
                }
            }
        }

        private static Assembly OnAssemblyResolve(object sender, ResolveEventArgs args)
        {
            try
            {
                AssemblyName req = new AssemblyName(args.Name);
                string fileName = req.Name + ".dll";

                string modCandidate = Path.Combine(ModDirectory, fileName);
                if (File.Exists(modCandidate))
                {
                    ModLogger.Info("AssemblyResolve: loading " + fileName + " from PoE2VietHoa/");
                    return Assembly.LoadFrom(modCandidate);
                }

                string managedCandidate = Path.Combine(ManagedDirectory, fileName);
                if (File.Exists(managedCandidate))
                {
                    return Assembly.LoadFrom(managedCandidate);
                }
            }
            catch (Exception ex)
            {
                ModLogger.Warn("AssemblyResolve error for '" + args.Name + "': " + ex.Message);
            }
            return null;
        }

        private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
        {
            if (s_HookedRuntime || args == null || args.LoadedAssembly == null)
            {
                return;
            }
            try
            {
                AssemblyName an = args.LoadedAssembly.GetName();
                if (an != null && string.Equals(an.Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase))
                {
                    TriggerRuntimeInit();
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error("OnAssemblyLoad error: " + ex);
            }
        }

        private static void TriggerRuntimeInit()
        {
            if (s_HookedRuntime)
            {
                return;
            }
            s_HookedRuntime = true;
            try
            {
                AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
            }
            catch
            {
            }

            ModRuntime.InitializeAfterAssemblyLoad();
        }
    }

    /// <summary>
    /// Runtime coordinator: loads config, PVH2 translation store, TMP SDF font metadata,
    /// applies Harmony patches, and keeps PoE2VietHoaController alive across scene transitions.
    /// </summary>
    public static class ModRuntime
    {
        public const string HarmonyId = "com.vnt93.poe2.viethoa";

        private static bool s_Initialized;
        private static Harmony s_Harmony;
        private static PoE2VietHoaController s_Controller;
        private static PoE2VietHoaGuiHost s_GuiHost;

        public static void InitializeAfterAssemblyLoad()
        {
            if (s_Initialized)
            {
                return;
            }
            s_Initialized = true;

            try
            {
                ModLogger.Info("Assembly-CSharp loaded. Initializing ConfigManager, TranslationStore, FontManager, and Harmony patches...");

                ConfigManager.Load(ModEntry.ModDirectory);
                // Read poe2_viethoa.pvh sequentially once (zero concurrent HDD seek contention), then
                // decompress & build its 91,767-entry dictionary on CPU Core 2 in parallel with Harmony.PatchAll()!
                Thread pvhWorker = TranslationStore.BeginLoadParallelAfterSequentialRead(
                    Path.Combine(ModEntry.ModDirectory, "poe2_viethoa.pvh"));
                FontManager.Init(Path.Combine(ModEntry.ModDirectory, "fonts"));

                s_Harmony = new Harmony(HarmonyId);
                s_Harmony.PatchAll(typeof(ModRuntime).Assembly);
                if (pvhWorker != null)
                {
                    pvhWorker.Join();
                }
                ModLogger.Info("Harmony.PatchAll + parallel PVH2 load completed cleanly.");

                SceneManager.sceneLoaded += OnSceneLoaded;
                ModLogger.Info("Subscribed to SceneManager.sceneLoaded.");
            }
            catch (Exception ex)
            {
                ModLogger.Error("ModRuntime.InitializeAfterAssemblyLoad failed: " + ex);
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            try
            {
                ModLogger.Info("Scene loaded: " + scene.name + " (mode=" + mode + ")");
                EnsureControllerAlive();
                // Keep SceneManager.sceneLoaded O(1) with ZERO Resources.FindObjectsOfTypeAll scans:
                // 100% of TextMeshPro.Awake / TextMeshProUGUI.Awake / UIDynamicFontSize.SetFont /
                // UICapitularLabel hooks swap fonts, preset materials, and standalone FontScale inline!
                FontManager.OnSceneLoadedLightweight(mode == LoadSceneMode.Single);

                // During the 10s idle companyintro splash screen (zero game disk I/O, 60 FPS message pump),
                // sequentially prefetch & GZip-decode the active font pack's 10 .tmpsdf faces in the background
                // so mainmenu, masterui, and in-game book/item/combat UIs never stall or spin-up an HDD!
                if (ConfigManager.Mode != LocalizationMode.EN &&
                    string.Equals(scene.name, "companyintro", StringComparison.OrdinalIgnoreCase))
                {
                    FontManager.StartBackgroundPrefetch(ConfigManager.Font);
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error("OnSceneLoaded error: " + ex);
            }
        }

        public static void EnsureControllerAlive()
        {
            if (s_Controller != null)
            {
                EnsureGuiHostAttached(s_Controller.gameObject);
                return;
            }
            try
            {
                GameObject existing = GameObject.Find("PoE2VietHoaController");
                if (existing != null)
                {
                    s_Controller = existing.GetComponent<PoE2VietHoaController>();
                    if (s_Controller != null)
                    {
                        EnsureGuiHostAttached(existing);
                        return;
                    }
                }

                GameObject go = new GameObject("PoE2VietHoaController");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.hideFlags = HideFlags.HideAndDontSave;
                s_Controller = go.AddComponent<PoE2VietHoaController>();
                EnsureGuiHostAttached(go);
                ModLogger.Info("Spawned PoE2VietHoaController + toggleable PoE2VietHoaGuiHost (DontDestroyOnLoad).");
            }
            catch (Exception ex)
            {
                ModLogger.Error("EnsureControllerAlive failed: " + ex);
            }
        }

        private static void EnsureGuiHostAttached(GameObject go)
        {
            if (go == null)
            {
                return;
            }
            if (s_GuiHost == null)
            {
                s_GuiHost = go.GetComponent<PoE2VietHoaGuiHost>();
                if (s_GuiHost == null)
                {
                    s_GuiHost = go.AddComponent<PoE2VietHoaGuiHost>();
                }
                s_GuiHost.enabled = false;
            }
        }

        internal static void SetGuiHostEnabled(bool enabled)
        {
            if (s_GuiHost != null && s_GuiHost.enabled != enabled)
            {
                s_GuiHost.enabled = enabled;
            }
        }

        public static void ApplyModeChange(LocalizationMode newMode, bool saveConfig, bool showToast)
        {
            ConfigManager.Mode = newMode;
            if (newMode == LocalizationMode.VI100 || newMode == LocalizationMode.VI50)
            {
                ConfigManager.LastVietnameseMode = newMode;
            }
            if (saveConfig)
            {
                ConfigManager.Save();
            }

            LocalizationPatches.RefreshLiveLocalization();
            FontManager.ApplyActiveFontLive();
            if (newMode != LocalizationMode.EN)
            {
                FontManager.StartBackgroundPrefetch(ConfigManager.Font);
            }
            LocalizationPatches.RefreshShipNameGenerators();

            if (showToast)
            {
                OverlayUI.ShowToast("Đã chuyển chế độ: " + ConfigManager.GetModeDisplayName(newMode));
            }
            ModLogger.Info("Switched mode to " + newMode);
        }

        public static void ApplyFontChange(string fontId, bool saveConfig, bool showToast)
        {
            if (string.IsNullOrEmpty(fontId))
            {
                return;
            }
            ConfigManager.Font = fontId;
            if (saveConfig)
            {
                ConfigManager.Save();
            }

            FontManager.ApplyActiveFontLive();
            if (ConfigManager.Mode != LocalizationMode.EN)
            {
                FontManager.StartBackgroundPrefetch(fontId);
            }
            LocalizationPatches.RefreshShipNameGenerators();

            if (showToast)
            {
                FontPackInfo pack = FontManager.GetActivePack();
                string label = pack != null ? pack.DisplayName : fontId;
                OverlayUI.ShowToast("Đã áp dụng phông chữ: " + label);
            }
            ModLogger.Info("Switched font to " + fontId);
        }

        public static bool IsGameLoadingSafe()
        {
            try
            {
                return Game.GameState.IsLoading;
            }
            catch
            {
                return false;
            }
        }

        public static void HotReloadAll()
        {
            try
            {
                ConfigManager.Load(ModEntry.ModDirectory);
                bool ok = TranslationStore.Load(Path.Combine(ModEntry.ModDirectory, "poe2_viethoa.pvh"));
                LocalizationPatches.RefreshLiveLocalization();
                FontManager.ApplyActiveFontLive();

                if (ok)
                {
                    OverlayUI.ShowToast(string.Format(
                        "Đã tải lại ({0} bảng, {1} chuỗi, {2} credits) • {3}",
                        TranslationStore.TableCount,
                        TranslationStore.TotalEntryCount,
                        TranslationStore.CreditCount,
                        ConfigManager.GetModeDisplayName(ConfigManager.Mode)
                    ));
                }
                else
                {
                    OverlayUI.ShowToast("Không tìm thấy hoặc lỗi đọc poe2_viethoa.pvh (xem poe2_viethoa.log)");
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error("HotReloadAll failed: " + ex);
                OverlayUI.ShowToast("Lỗi tải lại bản dịch (xem poe2_viethoa.log)");
            }
        }
    }

    /// <summary>
    /// Lightweight lifecycle/hotkey controller. Intentionally declares NO OnGUI() method so Unity's
    /// legacy GUIManager never fires Layout/Repaint/MouseMove/MouseDrag events during gameplay, and
    /// performs ZERO periodic or post-scene Resources.FindObjectsOfTypeAll sweeps.
    /// </summary>
    public class PoE2VietHoaController : MonoBehaviour
    {
        private void Awake()
        {
            UnityEngine.Object.DontDestroyOnLoad(this.gameObject);
        }

        private void Start()
        {
            FontManager.OnSceneLoadedLightweight(false);
            OverlayUI.RefreshFastFlags();
        }

        private void Update()
        {
            try
            {
                OverlayUI.RefreshFastFlags();

                // Execute any heavy font/mode/localization/config actions queued from OnGUI()
                // strictly here in Update() (outside the render / SceneCulling phase!).
                OverlayUI.ProcessPendingActions();
                OverlayUI.HandleHotkeys();
                OverlayUI.ProcessPendingActions();
            }
            catch (Exception ex)
            {
                ModLogger.Error("Controller.Update error: " + ex);
            }
        }
    }

    /// <summary>
    /// Dedicated IMGUI host component kept disabled (enabled = false) whenever no modal,
    /// main-menu notice strip, or toast is visible — eliminating 100% of Unity IMGUI
    /// per-frame and per-MouseMove/MouseDrag overhead while sailing on the World Map.
    /// </summary>
    public sealed class PoE2VietHoaGuiHost : MonoBehaviour
    {
        private void OnGUI()
        {
            try
            {
                OverlayUI.Draw();
            }
            catch (Exception ex)
            {
                ModLogger.Error("GuiHost.OnGUI error: " + ex);
            }
        }
    }
}
