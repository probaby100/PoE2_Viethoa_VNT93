# Pillars of Eternity II: Deadfire `v5.1.0.266319` — PoE2VietHoa RAM Mod (Source Code)

- **Author:** AI & VNT93 (100% Free Localization)
- **License:** MIT License
- **Target Engine:** Unity `2019.4.41f1` x64 (`MonoBleedingEdge`), *Pillars of Eternity II: Deadfire* `v5.1.0.266319` (Base + *Beast of Winter* + *Seeker, Slayer, Survivor* + *The Forgotten Sanctum* + Turn-Based Mode)
- **Loader:** UnityDoorstop v4.5.0 (`winhttp.dll` + `doorstop_config.ini`) + Lib.Harmony `2.3.3.0` (`0Harmony.dll`)
- **Zero Vanilla Modifications & 100% Offline:** Never modifies any vanilla game file, contains zero `.exe` files, makes zero network requests, and coexists cleanly with `override/` mods.

## Source Files (7 Modules)

1. `DoorstopEntrypoint.cs` — `Doorstop.Entrypoint.Start()`, `AppDomain.AssemblyResolve` for `PoE2VietHoa\0Harmony.dll`, `Assembly-CSharp` load bootstrap, `PoE2VietHoaController` (`DontDestroyOnLoad`), and `PoE2VietHoa\poe2_viethoa.log` logger.
2. `ConfigManager.cs` — UTF-8 `PoE2VietHoa\config.ini` persistence (`Mode`, `Font`, per-pack `FontScale`, `ShowMenuNotice`, `FirstRunDone`, `Ctrl+F10` / `F9` / `F11` keybinds).
3. `TranslationStore.cs` — `PVH2` GZip + CRC32 binary loader into `O(1)` RAM dictionaries for `VI100` & `VI50` (with `DefaultText` + `FemaleText` + `Credits`), plus unconditional `ApplyTacticalStringFixups()` mirroring `Game.StringTableManager.ReplaceSubclassBonusLine` on Black Jacket `game/gui#5250` & `game/abilities#5168`.
4. `LocalizationPatches.cs` — Harmony patches for `Game.StringTableManager.GetText(string, int, Gender)` (leaving `CurrentLanguage = "english"` and `FemaleVersionExists` untouched for 100% English VO), `Game.Chatter.GetNodeText` speaker-gender bugfix routing NPC/companion chatter to `StringTableManager.PlayerGender`, non-StringTable Main Menu DLC & News hooks (`ProductConfiguration.AvailablePackage`, `PackageModel`, `NewsModel`, `UIDLCDisplayWindow.OnAvailablePackagesChanged`, `UIInstalledPackageHighlight.OnHover`), `Game.UI.Credits.LoadCredits()` coroutine wrapper for `<localized_text>` role headers, and live `OnLanguageChanged` + `Glossary.BuildEntries()` + DLC/News/Conversation refresh.
5. `TmpSdfFontLoader.cs` — Exact `P2SF v1` GZip + CRC32 Alpha8 SDF binary decoder (`ParseP2sfFile`) and Unity `TMP_FontAsset` cloner (`InstantiateFromVanilla`) following `02_fonts/font_pack_contract.json` (`ShaderUtilities.GetShaderPropertyIDs()` guard, unique material name preventing `Logo`/`Regular` `materialHashCode` collision, non-null `kerningPairs`, cloned `fontWeights` array).
6. `FontPatches.cs` — Lazy dual-pack TMP SDF manager (`EspinosaNova_VH` & `BeVietnamPro`), canonical `font.name` mapping covering `resources.assets` + `globalprefabs.unity3d` duplicates without ever mutating `UIDynamicFontManager.Tmp*` or `EspinosaNova-Ornaments SDF`, preset material unwrapping (`UIPanel.GeneratedMaterial.OriginalMaterial`) preserving custom shaders (`World-Map-Water`, `GLOW_ON`, `BEVEL_ON Metal`, `ShipName`, `DropShadow`, `Outline`, `Credits`), 0-arg `ForceMeshUpdate()` gated on `activeInHierarchy && enabled`, two-way `UICapitularLabel` live toggle & non-illuminated `BeVietnamPro` drop-cap cap-top alignment (`AlignNonIlluminatedCapitular` + `UIDynamicFontSize.SetFont()`), `UIPanel` material cache cleanup, and one-shot pinned `BeVietnamPro/fonts.bundle` loader for `OverlayUI`.
7. `OverlayUI.cs` — Deep-sea parchment/bronze IMGUI First-Launch Picker, `Ctrl + F10` control panel (Mode + TMP SDF Pack + `FontScale` slider + VNT93 notice toggle), `F9` quick EN/VI toggle + toast, `F11` live reload, strict `OnGUI() -> Update()` action deferral (zero mesh/font/scene mutations inside `OnGUI()`), stateless zero-leak input locking across `UICamera` / `InGameUIManager` / `UIWindowManager` / `GameInput` / `MouseInput` / `CameraControl` / `Player` / `WorldMapPlayer` / `EventSystem` with post-close mouse/ESC release cooldown, stateless auto-pause (`TimeController.UpdateTimeScale` + `TacticalModeManager.OnyxUpdate`), and `TMP_InputField`-aware hotkey gating.

## Build Instructions (Windows .NET Framework 4.x `csc.exe`)

Run the automated build script:
```powershell
python "_Du_Lieu_Lam_Viec\scripts\build_mod.py"
```

Or invoke `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` directly with `/nostdlib+ /optimize+ /warnaserror+ /warn:4 /nowarn:1685 /langversion:5` referencing `d:\Pillars of Eternity II\PillarsOfEternityII_Data\Managed\*.dll` and `PoE2VietHoa\0Harmony.dll`.

## Verification

Verify 100% of `[HarmonyPatch]` targets, parameter signatures, private reflected fields/methods, Doorstop entrypoint, and the Zero-`.exe` rule:
```powershell
python "_Du_Lieu_Lam_Viec\scripts\verify_harmony_targets.py"
```
