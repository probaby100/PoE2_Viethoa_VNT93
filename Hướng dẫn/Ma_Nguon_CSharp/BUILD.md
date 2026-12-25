# Pillars of Eternity II: Deadfire `v5.1.0.266319` — PoE2VietHoa Mod (Source Code)

- **Author:** AI & VNT93 (100% Free Localization)
- **License:** MIT License
- **Target Engine:** Unity `2019.4.41f1` x64 (`MonoBleedingEdge`), *Pillars of Eternity II: Deadfire* `v5.1.0.266319` (Base + Beast of Winter + Seeker, Slayer, Survivor + The Forgotten Sanctum + Turn-Based Mode + Credits + non-StringTable DLC/News UI)
- **Loader:** UnityDoorstop v4.5.0 (`winhttp.dll` + `doorstop_config.ini`) + Lib.Harmony `2.3.3.0` (`0Harmony.dll`)
- **Zero Vanilla Modifications & 100% Offline:** Never modifies any vanilla game file, contains zero `.exe` files, and makes zero network requests.

## Source Files

1. `DoorstopEntrypoint.cs` — `Doorstop.Entrypoint.Start()`, `AppDomain.AssemblyResolve` for `PoE2VietHoa/0Harmony.dll`, bootstrap controller (`DontDestroyOnLoad`), background prefetch on `companyintro`, and `StreamWriter` logger (`PoE2VietHoa/poe2_viethoa.log`).
2. `ConfigManager.cs` — UTF-8 `PoE2VietHoa/config.ini` persistence (`Mode`, `Font`, per-font scale multipliers, `ShowMenuNotice`, `FirstRunDone`, keybinds).
3. `TranslationStore.cs` — `PVH2` GZip + CRC32 binary loader into lock-free `ConcurrentDictionary` stores for `VI100` & `VI50` (`DefaultText` + `FemaleText`, `Credits`, non-StringTable DLC/News UI) with background unpacking and live `F11` hot-reload.
4. `LocalizationPatches.cs` — Harmony patches for `StringTableManager.GetText`, `Game.Chatter::GetNodeText` (Watcher gender routing), `Credits`, DLC/News UI (`AvailablePackage`, `PackageModel`, `NewsModel`), Black Jacket 7-line fixup, `MouseInput` / `VirtualMouse.Instance` safety guards, and live refresh on `F9` / `Ctrl + F10`.
5. `TmpSdfFontLoader.cs` — Pre-baked `P2SF v1` 2048×2048 TextMeshPro SDF atlas loader with GPU upload (`makeNoLongerReadable=true`) and immediate managed memory cleanup.
6. `FontPatches.cs` — Non-destructive `TMP_FontAsset` / material preset swapping (`EspinosaNova_VH` & `BeVietnamPro`), 4-uniform atlas-geometry sync, two-way `UICapitularLabel` drop-cap synchronization (`Capitular2` `UIAnchor` lock & non-illuminated alignment), and `Update()`-queued safe `ForceMeshUpdate()`.
7. `OverlayUI.cs` — First-Launch Picker, `Ctrl + F10` control panel, `F9` quick EN/VI toggle, `F11` hot reload, stateless input-blocking & pause guard, and hibernating IMGUI host (`PoE2VietHoaGuiHost`).

## Build Instructions (Windows .NET Framework 4.x `csc.exe`)

Compile all 7 `.cs` files into `PoE2VietHoa.dll` using `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" `
  /nologo /target:library /nostdlib+ /optimize+ /warnaserror+ /warn:4 /nowarn:1685 /langversion:5 /utf8output `
  /out:"PoE2VietHoa.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\mscorlib.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\System.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\System.Core.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\System.Xml.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.AssetBundleModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.CoreModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.IMGUIModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.InputLegacyModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.TextRenderingModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.UI.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\UnityEngine.UIModule.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\Assembly-CSharp.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\OEICommon.dll" `
  /r:"<GameDir>\PillarsOfEternityII_Data\Managed\OEIFormats.dll" `
  /r:"0Harmony.dll" `
  DoorstopEntrypoint.cs ConfigManager.cs TranslationStore.cs LocalizationPatches.cs TmpSdfFontLoader.cs FontPatches.cs OverlayUI.cs
```
