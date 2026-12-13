using System;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

[assembly: AssemblyTitle("PoE2VietHoa")]
[assembly: AssemblyDescription("Pillars of Eternity II: Deadfire v5.1.0.266319 Vietnamese Localization RAM Mod (Unity 2019.4 Mono)")]
[assembly: AssemblyProduct("PoE2VietHoa")]
[assembly: AssemblyCopyright("Dich boi AI - Hieu chinh boi VNT93 (MIT License / Free Localization)")]
[assembly: AssemblyVersion("1.0.3.0")]
[assembly: AssemblyFileVersion("1.0.3.0")]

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
        private static bool s_Initialized;

        public static void Init(string modDir)
        {
            lock (s_Lock)
            {
                try
                {
                    if (!Directory.Exists(modDir))
                    {
                        Directory.CreateDirectory(modDir);
                    }
                    s_LogPath = Path.Combine(modDir, "poe2_viethoa.log");
                    File.WriteAllText(
                        s_LogPath,
                        "================================================================\r\n" +
                        "PoE2VietHoa v1.0.3 — Pillars of Eternity II: Deadfire Vietnamese Mod\r\n" +
                        "Session Start (UTC): " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n" +
                        "Mod Directory: " + modDir + "\r\n" +
                        "================================================================\r\n",
                        new UTF8Encoding(false)
                    );
                    s_Initialized = true;
                }
                catch
                {
                    s_Initialized = false;
                }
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
                if (!s_Initialized || string.IsNullOrEmpty(s_LogPath))
                {
                    return;
                }
                try
                {
                    string line = "[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] [" + level + "] " + message + "\r\n";
                    File.AppendAllText(s_LogPath, line, new UTF8Encoding(false));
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
                TranslationStore.Load(Path.Combine(ModEntry.ModDirectory, "poe2_viethoa.pvh"));
                FontManager.Init(Path.Combine(ModEntry.ModDirectory, "fonts"));

                s_Harmony = new Harmony(HarmonyId);
                s_Harmony.PatchAll(typeof(ModRuntime).Assembly);
                ModLogger.Info("Harmony.PatchAll completed cleanly.");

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
                FontManager.OnSceneLoaded();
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
                        return;
                    }
                }

                GameObject go = new GameObject("PoE2VietHoaController");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.hideFlags = HideFlags.HideAndDontSave;
                s_Controller = go.AddComponent<PoE2VietHoaController>();
                ModLogger.Info("Spawned PoE2VietHoaController (DontDestroyOnLoad).");
            }
            catch (Exception ex)
            {
                ModLogger.Error("EnsureControllerAlive failed: " + ex);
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

    public class PoE2VietHoaController : MonoBehaviour
    {
        private float m_PeriodicSweepTimer;

        private void Awake()
        {
            UnityEngine.Object.DontDestroyOnLoad(this.gameObject);
            FontManager.EnsureOverlayFontsLoaded();
        }

        private void Start()
        {
            FontManager.OnSceneLoaded();
        }

        private void Update()
        {
            try
            {
                // Execute any heavy font/mode/localization/config actions queued from OnGUI()
                // strictly here in Update() (outside the render / SceneCulling phase!).
                OverlayUI.ProcessPendingActions();
                OverlayUI.HandleHotkeys();
                OverlayUI.ProcessPendingActions();

                m_PeriodicSweepTimer += Time.unscaledDeltaTime;
                if (m_PeriodicSweepTimer >= 2.0f)
                {
                    m_PeriodicSweepTimer = 0f;
                    if (!ModRuntime.IsGameLoadingSafe())
                    {
                        FontManager.SweepStandaloneLabelsIfNeeded();
                    }
                }
            }
            catch (Exception ex)
            {
                ModLogger.Error("Controller.Update error: " + ex);
            }
        }

        private void OnGUI()
        {
            try
            {
                OverlayUI.Draw();
            }
            catch (Exception ex)
            {
                ModLogger.Error("Controller.OnGUI error: " + ex);
            }
        }
    }
}
