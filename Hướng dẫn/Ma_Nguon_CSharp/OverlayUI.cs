using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Game;
using Game.UI;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PoE2VietHoa
{
    public static class OverlayUI
    {
        // Cached static GameInput fields cleared when blocking so drags/double-clicks/number keys
        // never survive across modal open/close transitions.
        private static readonly FieldInfo s_GiFirstMouseControlDownField =
            AccessTools.Field(typeof(GameInput), "s_firstMouseControlDown");
        private static readonly FieldInfo s_GiMouseIsDragControlField =
            AccessTools.Field(typeof(GameInput), "s_mouseIsDragControl");
        private static readonly FieldInfo s_GiMouseIsDragControlBeginField =
            AccessTools.Field(typeof(GameInput), "s_mouseIsDragControlBegin");
        private static readonly FieldInfo s_GiMouseIsDragControlEndedField =
            AccessTools.Field(typeof(GameInput), "s_mouseIsDragControlEnded");
        private static readonly FieldInfo s_GiDoublePressTimerField =
            AccessTools.Field(typeof(GameInput), "s_doublePressTimer");
        private static readonly FieldInfo s_GiDoublePressKeyField =
            AccessTools.Field(typeof(GameInput), "s_doublePressKey");
        private static readonly FieldInfo s_GiNumberPressedAlphaField =
            AccessTools.Field(typeof(GameInput), "s_NumberPressedAlpha");
        private static readonly FieldInfo s_GiNumberPressedKeypadField =
            AccessTools.Field(typeof(GameInput), "s_NumberPressedKeypad");
        private static readonly FieldInfo s_GiCancelTargetedAttackField =
            AccessTools.Field(typeof(GameInput), "s_cancelTargetedAttack");

        // Cached NGUI UICamera & Player drag fields so opening Ctrl+F10 or hovering the Main Menu
        // notice strip cleanly releases hover/tooltip/mouse-press/marquee states instead of leaving them stuck.
        private static readonly FieldInfo s_UiCamHoverField =
            AccessTools.Field(typeof(UICamera), "mHover");
        private static readonly FieldInfo s_UiCamTooltipField =
            AccessTools.Field(typeof(UICamera), "mTooltip");
        private static readonly FieldInfo s_UiCamTooltipTimeField =
            AccessTools.Field(typeof(UICamera), "mTooltipTime");
        private static readonly FieldInfo s_UiCamMouseField =
            AccessTools.Field(typeof(UICamera), "mMouse");
        private static readonly FieldInfo s_UiCamListField =
            AccessTools.Field(typeof(UICamera), "mList");
        private static readonly FieldInfo s_PlayerIsSelectingField =
            AccessTools.Field(typeof(Player), "m_isSelecting");

        // Cached GripDigital.Poe2.MouseInput private fields/methods so our null-safe VirtualMouse.Instance
        // guards prevent MouseInput..cctor premature initialization (and vanilla LoadScene(Single) VirtualMouse
        // destruction) from ever throwing NullReferenceException during inventory swaps, stack splits, or
        // World Map ship/island hover exits.
        private static readonly FieldInfo s_MouseInputWasMouseOnField =
            AccessTools.Field(typeof(GripDigital.Poe2.MouseInput), "_wasMouseOn");
        private static readonly FieldInfo s_MouseInputResetPosField =
            AccessTools.Field(typeof(GripDigital.Poe2.MouseInput), "_resetPosition");
        private static readonly MethodInfo s_MouseInputSetResetPosMethod =
            AccessTools.Method(typeof(GripDigital.Poe2.MouseInput), "SetResetPosition", Type.EmptyTypes);
        private static readonly MethodInfo s_MouseInputClearResetPosMethod =
            AccessTools.Method(typeof(GripDigital.Poe2.MouseInput), "ClearResetPosition", Type.EmptyTypes);

        // Pre-computed O(1) fast flags updated once per frame in RefreshFastFlags() and immediately
        // on every modal/toast/notice transition so all 54 Harmony input/pause hooks execute a single
        // static bool read (~0.3 ns, ZERO method calls, ZERO try/catch, ZERO UIMainMenuManager lookups
        // during gameplay and World Map sailing!).
        internal static bool s_IsModalOpenFast;
        internal static bool s_BlockGameInputFast;
        internal static bool s_BlockPointerFast;
        internal static bool s_ShowNoticeFast;
        internal static bool s_ShowFirstRunFast;
        internal static bool s_ModalPausingGameFast;

        public static bool IsModalOpen
        {
            get { return s_IsModalOpenFast; }
        }

        /// <summary>
        /// True whenever either the Ctrl+F10 panel or First-Run Picker is open, OR during the
        /// post-close release cooldown until all mouse buttons + Escape + toggle hotkey have been
        /// released plus 2 full Update frames (prevents MouseUp / ESC leakage into gameplay).
        /// </summary>
        public static bool ShouldBlockGameInput
        {
            get { return s_BlockGameInputFast; }
        }

        private static bool IsPointerOverMainMenuNoticeLive()
        {
            Vector3 mp = Input.mousePosition;
            Vector2 guiPos = new Vector2(mp.x, Screen.height - mp.y);
            return GetMainMenuNoticeRect().Contains(guiPos);
        }

        public static bool IsPointerOverMainMenuNotice
        {
            get
            {
                if (s_BlockGameInputFast || !s_ShowNoticeFast)
                {
                    return false;
                }
                return IsPointerOverMainMenuNoticeLive();
            }
        }

        public static bool ShouldBlockPointerInput
        {
            get { return s_BlockPointerFast || (s_ShowNoticeFast && IsPointerOverMainMenuNoticeLive()); }
        }

        public static bool IsModalPausingGame()
        {
            return s_ModalPausingGameFast;
        }

        /// <summary>
        /// Computes all fast overlay state flags once per frame (or on state change) and toggles
        /// PoE2VietHoaGuiHost.enabled so Unity's legacy IMGUI pipeline sleeps completely (0.000ms,
        /// 0 MouseMove/MouseDrag events) whenever no modal, notice strip, or toast is visible.
        /// </summary>
        internal static void RefreshFastFlags()
        {
            bool inMainMenu = false;
            try
            {
                inMainMenu = UIMainMenuManager.InMainMenu;
            }
            catch
            {
                inMainMenu = false;
            }

            bool cleanMainMenu = inMainMenu && IsCleanMainMenu();
            bool showFirstRun = !ConfigManager.FirstRunDone && !s_FirstRunDismissedThisSession && !s_ShowPanel && cleanMainMenu;
            bool modalOpen = s_ShowPanel || showFirstRun;
            bool blockGameInput = modalOpen || s_ReleaseCooldownActive;
            bool showNotice = !modalOpen && ConfigManager.ShowMenuNotice && cleanMainMenu;

            bool hasToast = !string.IsNullOrEmpty(s_ToastText);
            if (hasToast && Time.unscaledTime > s_ToastExpireTime)
            {
                s_ToastText = null;
                hasToast = false;
            }

            bool modalPausing = false;
            if (modalOpen && !inMainMenu)
            {
                try
                {
                    modalPausing = !GameState.IsLoading;
                }
                catch
                {
                    modalPausing = false;
                }
            }

            s_ShowFirstRunFast = showFirstRun;
            s_IsModalOpenFast = modalOpen;
            s_BlockGameInputFast = blockGameInput;
            s_ShowNoticeFast = showNotice;
            s_BlockPointerFast = blockGameInput || s_NoticePressActive;
            s_ModalPausingGameFast = modalPausing;

            bool needsGui = modalOpen || showNotice || hasToast;
            if (modalOpen && ConfigManager.Mode != LocalizationMode.EN)
            {
                // Ensure the active pack's remaining .tmpsdf faces are pre-decoded without allocating
                // ~45 MB of LOH staging buffers for an unselected pack on 8 GB RAM machines.
                FontManager.StartBackgroundPrefetch(ConfigManager.Font);
            }
            ModRuntime.SetGuiHostEnabled(needsGui);
        }

        // =====================================================================
        // Stateless Harmony Input-Blocking & Auto-Pause Patches
        // NEVER mutates Deadfire's shared GameInput.DisableInput or TimeController.m_UiPaused
        // fields so cutscenes/menus can never become permanently stuck.
        // =====================================================================

        // 1. NGUI UICamera (blocks mouse clicks, hover, drags, touches, OnInput, OnScroll, tooltips)
        [HarmonyPatch(typeof(UICamera), "Update", new Type[0])]
        private static class Patch_UICamera_Update
        {
            private static bool Prefix()
            {
                if (s_BlockGameInputFast)
                {
                    ClearNguiHoverAndTooltips(true);
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(UICamera), "ProcessMouse", new Type[0])]
        private static class Patch_UICamera_ProcessMouse
        {
            private static bool Prefix()
            {
                if (s_BlockPointerFast || (s_ShowNoticeFast && IsPointerOverMainMenuNoticeLive()))
                {
                    // Clearing mHover/mTooltip here also prevents UICamera.Update() from sending
                    // OnScroll or ShowTooltip(true) to a stale behind-button while hovering MainMenuNotice!
                    ClearNguiHoverAndTooltips(s_BlockGameInputFast);
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(UICamera), "ProcessOthers", new Type[0])]
        private static class Patch_UICamera_ProcessOthers
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        // 2. InGameUIManager (reports mouse over UI + blocks scroll + keeps normal cursor & clears world hover)
        [HarmonyPatch(typeof(InGameUIManager), "get_MouseOverUI", new Type[0])]
        private static class Patch_InGameUIManager_get_MouseOverUI
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(InGameUIManager), "get_MouseOverUIBlockScroll", new Type[0])]
        private static class Patch_InGameUIManager_get_MouseOverUIBlockScroll
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(InGameUIManager), "OnyxUpdate", new Type[0])]
        private static class Patch_InGameUIManager_OnyxUpdate
        {
            private static void Postfix()
            {
                if (s_BlockGameInputFast)
                {
                    ClearResidualGameInput();
                }
            }
        }

        // 3. UIWindowManager (blocks keyboard/mouse availability for HUD windows & hotkeys)
        [HarmonyPatch(typeof(UIWindowManager), "get_MouseInputAvailable", new Type[0])]
        private static class Patch_UIWindowManager_get_MouseInputAvailable
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(UIWindowManager), "get_KeyInputAvailable", new Type[0])]
        private static class Patch_UIWindowManager_get_KeyInputAvailable
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        // 4. GameInput (blocks OnyxUpdate picking/OnHandleInput/drags + every direct query overload)
        [HarmonyPatch(typeof(GameInput), "OnyxUpdate", new Type[0])]
        private static class Patch_GameInput_OnyxUpdate
        {
            private static bool Prefix()
            {
                if (s_BlockGameInputFast)
                {
                    ClearGameInputStatics();
                    GameInput.HandleAllClicks();
                    GameInput.HandleAllKeys();
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetMouseButton", new Type[] { typeof(int), typeof(bool) })]
        private static class Patch_GameInput_GetMouseButton
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetMouseButtonDown", new Type[] { typeof(int), typeof(bool) })]
        private static class Patch_GameInput_GetMouseButtonDown
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetMouseButtonUp", new Type[] { typeof(int), typeof(bool) })]
        private static class Patch_GameInput_GetMouseButtonUp
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetAnyMouseButtonDown", new Type[] { typeof(bool) })]
        private static class Patch_GameInput_GetAnyMouseButtonDown
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetAnyMouseButtonUp", new Type[] { typeof(bool) })]
        private static class Patch_GameInput_GetAnyMouseButtonUp
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetKeyDown", new Type[] { typeof(KeyCode), typeof(bool) })]
        private static class Patch_GameInput_GetKeyDown
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetKeyUp", new Type[] { typeof(KeyCode), typeof(bool) })]
        private static class Patch_GameInput_GetKeyUp
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControl", new Type[] { typeof(KeyControl), typeof(bool) })]
        private static class Patch_GameInput_GetControl
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlDown", new Type[] { typeof(KeyControl), typeof(bool) })]
        private static class Patch_GameInput_GetControlDown
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlUp", new Type[] { typeof(KeyControl), typeof(bool) })]
        private static class Patch_GameInput_GetControlUp
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlHeld", new Type[] { typeof(KeyControl) })]
        private static class Patch_GameInput_GetControlHeld
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlDownWithRepeat", new Type[] { typeof(KeyControl), typeof(bool) })]
        private static class Patch_GameInput_GetControlDownWithRepeat
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlDownWithoutModifiersWithRepeat", new Type[] { typeof(KeyControl), typeof(bool) })]
        private static class Patch_GameInput_GetControlDownWithoutModifiersWithRepeat
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetDragStart", new Type[] { typeof(KeyCode) })]
        private static class Patch_GameInput_GetDragStart
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetDragged", new Type[] { typeof(KeyCode) })]
        private static class Patch_GameInput_GetDragged
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetDragEnd", new Type[] { typeof(KeyCode) })]
        private static class Patch_GameInput_GetDragEnd
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetHeld", new Type[] { typeof(KeyCode) })]
        private static class Patch_GameInput_GetHeld
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetDoublePressed", new Type[] { typeof(KeyCode), typeof(bool) })]
        private static class Patch_GameInput_GetDoublePressed
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetShiftkey", new Type[0])]
        private static class Patch_GameInput_GetShiftkey
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetControlkey", new Type[0])]
        private static class Patch_GameInput_GetControlkey
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetAltkey", new Type[0])]
        private static class Patch_GameInput_GetAltkey
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetCommandkey", new Type[0])]
        private static class Patch_GameInput_GetCommandkey
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "get_MouseDelta", new Type[0])]
        private static class Patch_GameInput_get_MouseDelta
        {
            private static bool Prefix(ref Vector3 __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = Vector3.zero;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "get_NumberPressed", new Type[0])]
        private static class Patch_GameInput_get_NumberPressed
        {
            private static bool Prefix(ref int __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = -1;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "get_AlphaNumberPressed", new Type[0])]
        private static class Patch_GameInput_get_AlphaNumberPressed
        {
            private static bool Prefix(ref int __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = -1;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "get_KeypadNumberPressed", new Type[0])]
        private static class Patch_GameInput_get_KeypadNumberPressed
        {
            private static bool Prefix(ref int __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = -1;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "IsKeyUpAvailable", new Type[] { typeof(KeyCode) })]
        private static class Patch_GameInput_IsKeyUpAvailable
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GameInput), "GetCancelTargetedAttack", new Type[0])]
        private static class Patch_GameInput_GetCancelTargetedAttack
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        // 5. GripDigital.Poe2.MouseInput & VirtualMouse (blocks virtual-mouse pass-throughs when modal is open
        // AND neutralizes the premature MouseInput..cctor / destroyed-VirtualMouse NullReferenceException bug
        // across MoveOffScreen, MoveOverWorldObject, SetPosition, Center, ResetPosition, HandleCursorVisibility,
        // and UpdateCursorPosition so inventory item swaps, stack splits, and WorldMap hover exits never throw!)
        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "get_InputAllowed", new Type[0])]
        private static class Patch_MouseInput_get_InputAllowed
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(GripDigital.VirtualMouse.VirtualMouse), "Create", new Type[0])]
        private static class Patch_VirtualMouse_Create
        {
            private static void Postfix()
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                if (vm != null && !GripDigital.Poe2.MouseInput.VirtualMouseOn)
                {
                    vm.Hide();
                    vm.SetPosition(9999f, 9999f);
                }
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "MoveOffScreen", new Type[0])]
        private static class Patch_MouseInput_MoveOffScreen
        {
            private static bool Prefix()
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                if (vm != null)
                {
                    vm.SetPosition(9999f, 9999f);
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "SetPosition", new Type[] { typeof(Vector3) })]
        private static class Patch_MouseInput_SetPosition
        {
            private static bool Prefix(Vector3 screenPos)
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                if (vm != null)
                {
                    vm.SetPosition(screenPos);
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "Center", new Type[0])]
        private static class Patch_MouseInput_Center
        {
            private static bool Prefix()
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                if (vm != null)
                {
                    vm.CenterCursor();
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "MoveOverWorldObject", new Type[] { typeof(Camera), typeof(MonoBehaviour) })]
        private static class Patch_MouseInput_MoveOverWorldObject
        {
            private static bool Prefix(Camera camera, MonoBehaviour targetObject)
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                if (vm == null || camera == null || targetObject == null)
                {
                    return false;
                }
                Vector3 pos;
                Usable usable = targetObject as Usable;
                if (usable != null)
                {
                    if (usable.HasIcon && usable.ActiveIcon != null)
                    {
                        pos = usable.ActiveIcon.GetScreenPosition();
                    }
                    else
                    {
                        pos = camera.WorldToScreenPoint(usable.GetIconWorldPosition());
                    }
                }
                else
                {
                    pos = camera.WorldToScreenPoint(targetObject.transform.position);
                }
                vm.SetPosition(pos);
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "ResetPosition", new Type[0])]
        private static class Patch_MouseInput_ResetPosition
        {
            private static bool Prefix()
            {
                if (s_MouseInputResetPosField != null)
                {
                    object boxed = s_MouseInputResetPosField.GetValue(null);
                    if (boxed is Vector3)
                    {
                        GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                        if (vm != null)
                        {
                            vm.SetPosition((Vector3)boxed);
                        }
                        if (s_MouseInputClearResetPosMethod != null)
                        {
                            s_MouseInputClearResetPosMethod.Invoke(null, null);
                        }
                    }
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "HandleCursorVisibility", new Type[] { typeof(bool) })]
        private static class Patch_MouseInput_HandleCursorVisibility
        {
            private static bool Prefix(bool canShowCursor)
            {
                GripDigital.VirtualMouse.VirtualMouse vm = GripDigital.VirtualMouse.VirtualMouse.Instance;
                bool virtualOn = GripDigital.Poe2.MouseInput.VirtualMouseOn;
                bool wasMouseOn = false;
                if (s_MouseInputWasMouseOnField != null)
                {
                    object val = s_MouseInputWasMouseOnField.GetValue(null);
                    if (val is bool)
                    {
                        wasMouseOn = (bool)val;
                    }
                }

                if (vm != null)
                {
                    if (vm.IsVisible)
                    {
                        if (!canShowCursor)
                        {
                            if (virtualOn && s_MouseInputSetResetPosMethod != null)
                            {
                                s_MouseInputSetResetPosMethod.Invoke(null, null);
                            }
                            vm.Hide();
                            vm.SetPosition(9999f, 9999f);
                        }
                        else if (!wasMouseOn && virtualOn)
                        {
                            vm.CenterCursor();
                        }
                    }
                    else if (canShowCursor)
                    {
                        if (virtualOn)
                        {
                            if (wasMouseOn)
                            {
                                if (s_MouseInputResetPosField != null)
                                {
                                    object boxed = s_MouseInputResetPosField.GetValue(null);
                                    if (boxed is Vector3)
                                    {
                                        vm.SetPosition((Vector3)boxed);
                                        if (s_MouseInputClearResetPosMethod != null)
                                        {
                                            s_MouseInputClearResetPosMethod.Invoke(null, null);
                                        }
                                    }
                                }
                            }
                            else
                            {
                                vm.CenterCursor();
                            }
                        }
                        vm.Show();
                    }
                }

                if (s_MouseInputWasMouseOnField != null)
                {
                    s_MouseInputWasMouseOnField.SetValue(null, virtualOn && canShowCursor);
                }
                return false;
            }
        }

        [HarmonyPatch(typeof(GripDigital.Poe2.MouseInput), "UpdateCursorPosition", new Type[0])]
        private static class Patch_MouseInput_UpdateCursorPosition
        {
            private static bool Prefix()
            {
                return GripDigital.VirtualMouse.VirtualMouse.Instance != null;
            }
        }

        // 6. CameraControl (blocks scrollwheel zoom, WASD pan, edge-of-screen pan, camera drag, double-click jump)
        [HarmonyPatch(typeof(CameraControl), "HandleInput", new Type[] { typeof(Camera) })]
        private static class Patch_CameraControl_HandleInput
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        // 7. Player (blocks movement/attack/casting/selection/shaping/worldmap clicks in both RTWP & Turn-Based Mode)
        [HarmonyPatch(typeof(Player), "get_BlockPlayerInput", new Type[0])]
        private static class Patch_Player_get_BlockPlayerInput
        {
            private static bool Prefix(ref bool __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(Player), "OnyxUpdate", new Type[0])]
        private static class Patch_Player_OnyxUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(Player), "ObjectClicked", new Type[] { typeof(Usable) })]
        private static class Patch_Player_ObjectClicked
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(Player), "UpdateCursor", new Type[0])]
        private static class Patch_Player_UpdateCursor
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(WorldMapPlayer), "OnyxUpdate", new Type[0])]
        private static class Patch_WorldMapPlayer_OnyxUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(GameCursor), "get_DesiredCursor", new Type[0])]
        private static class Patch_GameCursor_get_DesiredCursor
        {
            private static bool Prefix(ref GameCursor.CursorType __result)
            {
                if (s_BlockGameInputFast)
                {
                    __result = GameCursor.CursorType.Normal;
                    return false;
                }
                return true;
            }
        }

        // 8. Stateless Auto-Pause while Ctrl+F10 modal is open in-game (RTWP + Turn-Based Mode)
        [HarmonyPatch(typeof(TimeController), "UpdateTimeScale", new Type[0])]
        private static class Patch_TimeController_UpdateTimeScale
        {
            private static void Postfix(TimeController __instance)
            {
                if (s_ModalPausingGameFast && __instance != null && !__instance.ProhibitPause)
                {
                    Time.timeScale = 0f;
                }
            }
        }

        [HarmonyPatch(typeof(TacticalModeManager), "OnyxUpdate", new Type[0])]
        private static class Patch_TacticalModeManager_OnyxUpdate
        {
            private static bool Prefix()
            {
                if (s_ModalPausingGameFast && Time.timeScale == 0f)
                {
                    return false;
                }
                return true;
            }
        }

        // 9. Remaining direct UnityEngine.Input bypasses in Deadfire UI
        [HarmonyPatch(typeof(UIDropdownMenu), "LateUpdate", new Type[0])]
        private static class Patch_UIDropdownMenu_LateUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(UIOptionsManager), "OnyxUpdate", new Type[0])]
        private static class Patch_UIOptionsManager_OnyxUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

#pragma warning disable 0618
        [HarmonyPatch(typeof(UIButtonKeyBinding), "Update", new Type[0])]
        private static class Patch_UIButtonKeyBinding_Update
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }
#pragma warning restore 0618

        [HarmonyPatch(typeof(UIInput), "OnyxUpdate", new Type[0])]
        private static class Patch_UIInput_OnyxUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(UINewsArticle), "Update", new Type[0])]
        private static class Patch_UINewsArticle_Update
        {
            private static bool Prefix()
            {
                return !(s_BlockPointerFast || (s_ShowNoticeFast && IsPointerOverMainMenuNoticeLive()));
            }
        }

        [HarmonyPatch(typeof(UICommandLine), "OnyxUpdate", new Type[0])]
        private static class Patch_UICommandLine_OnyxUpdate
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(CompanyIntroductionManager), "Update", new Type[0])]
        private static class Patch_CompanyIntroductionManager_Update
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        [HarmonyPatch(typeof(EventSystem), "Update", new Type[0])]
        private static class Patch_EventSystem_Update
        {
            private static bool Prefix()
            {
                return !s_BlockGameInputFast;
            }
        }

        // =====================================================================
        // Overlay State & Deferred Action Queue (OnGUI -> Update)
        // =====================================================================

        private static bool s_ShowPanel;
        private static bool s_FirstRunDismissedThisSession;
        private static LocalizationMode s_FirstRunSelectedMode = LocalizationMode.VI100;
        private static string s_FirstRunSelectedFont = ConfigManager.DefaultFontId;
        private static bool s_FirstRunDefaultsSeeded;

        private static bool s_ReleaseCooldownActive;
        private static int s_ReleaseCooldownFrames;
        private static bool s_WasModalOpen;
        private static bool s_NoticePressActive;

        // Pending actions queued from OnGUI() and executed strictly inside Update()
        private static bool s_PendingSyncPause;
        private static bool s_HasPendingHeavyAction;
        private static bool s_PendingFirstRunApply;
        private static LocalizationMode s_PendingFirstRunMode = LocalizationMode.VI100;
        private static string s_PendingFirstRunFont = ConfigManager.DefaultFontId;
        private static bool s_HasPendingModeChange;
        private static LocalizationMode s_PendingMode = LocalizationMode.VI100;
        private static bool s_PendingModeSaveConfig;
        private static string s_PendingFontId;
        private static string s_PendingScaleResetFontId;
        private static bool s_PendingHotReload;
        private static bool s_PendingSaveConfig;

        private static string s_ToastText;
        private static float s_ToastExpireTime;

        private static float s_PendingScaleValue = -1f;
        private static float s_PendingScaleChangeTime = -1f;

        private static bool s_StylesReady;
        private static Font s_LastRequestedFont;
        private static Font s_LastRequestedBoldFont;
        private static Texture2D s_TexBackdrop;
        private static Texture2D s_TexPanelBg;
        private static Texture2D s_TexHeaderBg;
        private static Texture2D s_TexCardBg;
        private static Texture2D s_TexCardSelectedBg;
        private static Texture2D s_TexBorderBronze;
        private static Texture2D s_TexButtonNormal;
        private static Texture2D s_TexButtonHover;
        private static Texture2D s_TexButtonActive;
        private static Texture2D s_TexNoticeBg;

        private static GUIStyle s_TitleStyle;
        private static GUIStyle s_SubtitleStyle;
        private static GUIStyle s_SectionStyle;
        private static GUIStyle s_BodyStyle;
        private static GUIStyle s_MutedStyle;
        private static GUIStyle s_ButtonStyle;
        private static GUIStyle s_SelectedButtonStyle;
        private static GUIStyle s_NoticeStyle;
        private static GUIStyle s_ToastStyle;

        public static void ShowToast(string message)
        {
            s_ToastText = message;
            s_ToastExpireTime = Time.unscaledTime + 2.8f;
            ModRuntime.SetGuiHostEnabled(true);
        }

        private static void ArmReleaseCooldown()
        {
            s_ReleaseCooldownActive = true;
            s_ReleaseCooldownFrames = 2;
            s_BlockGameInputFast = true;
            s_BlockPointerFast = true;
        }

        private static void TickReleaseCooldown()
        {
            if (s_NoticePressActive &&
                !Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetMouseButton(2))
            {
                s_NoticePressActive = false;
                if (!s_IsModalOpenFast && !s_ReleaseCooldownActive)
                {
                    ArmReleaseCooldown();
                }
                RefreshFastFlags();
            }

            bool modalNow = s_IsModalOpenFast;
            if (s_WasModalOpen && !modalNow && !s_ReleaseCooldownActive)
            {
                ArmReleaseCooldown();
            }
            s_WasModalOpen = modalNow;

            if (!s_ReleaseCooldownActive || modalNow)
            {
                return;
            }

            bool anyHeld =
                Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetMouseButton(2) ||
                Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2) ||
                Input.GetKey(KeyCode.Escape) || Input.GetKeyUp(KeyCode.Escape) ||
                (ConfigManager.ToggleMenuChord.Key != KeyCode.None &&
                 (Input.GetKey(ConfigManager.ToggleMenuChord.Key) || Input.GetKeyUp(ConfigManager.ToggleMenuChord.Key)));

            if (anyHeld)
            {
                s_ReleaseCooldownFrames = 2;
                return;
            }

            if (s_ReleaseCooldownFrames > 0)
            {
                s_ReleaseCooldownFrames--;
                return;
            }

            s_ReleaseCooldownActive = false;
            RefreshFastFlags();
        }

        private static void ClearGameInputStatics()
        {
            try
            {
                if (s_GiFirstMouseControlDownField != null) s_GiFirstMouseControlDownField.SetValue(null, KeyCode.None);
                if (s_GiMouseIsDragControlField != null) s_GiMouseIsDragControlField.SetValue(null, KeyCode.None);
                if (s_GiMouseIsDragControlBeginField != null) s_GiMouseIsDragControlBeginField.SetValue(null, KeyCode.None);
                if (s_GiMouseIsDragControlEndedField != null) s_GiMouseIsDragControlEndedField.SetValue(null, KeyCode.None);
                if (s_GiDoublePressTimerField != null) s_GiDoublePressTimerField.SetValue(null, 0f);
                if (s_GiDoublePressKeyField != null) s_GiDoublePressKeyField.SetValue(null, KeyCode.None);
                if (s_GiNumberPressedAlphaField != null) s_GiNumberPressedAlphaField.SetValue(null, -1);
                if (s_GiNumberPressedKeypadField != null) s_GiNumberPressedKeypadField.SetValue(null, -1);
                if (s_GiCancelTargetedAttackField != null) s_GiCancelTargetedAttackField.SetValue(null, false);
            }
            catch
            {
            }
        }

        private static void ClearNguiHoverAndTooltips(bool releaseActivePresses)
        {
            try
            {
                if (s_UiCamHoverField != null)
                {
                    GameObject prevHover = s_UiCamHoverField.GetValue(null) as GameObject;
                    if (prevHover != null)
                    {
                        UICamera.Highlight(prevHover, false);
                        s_UiCamHoverField.SetValue(null, null);
                    }
                }
                if (UICamera.hoveredObject != null)
                {
                    UICamera.hoveredObject = null;
                }

                if (s_UiCamListField != null && s_UiCamTooltipField != null && s_UiCamTooltipTimeField != null)
                {
                    List<UICamera> cams = s_UiCamListField.GetValue(null) as List<UICamera>;
                    if (cams != null)
                    {
                        for (int i = 0; i < cams.Count; i++)
                        {
                            UICamera cam = cams[i];
                            if (cam == null)
                            {
                                continue;
                            }
                            object ttTimeObj = s_UiCamTooltipTimeField.GetValue(cam);
                            if (ttTimeObj is float && (float)ttTimeObj != 0f)
                            {
                                s_UiCamTooltipTimeField.SetValue(cam, 0f);
                            }
                            GameObject tt = s_UiCamTooltipField.GetValue(cam) as GameObject;
                            if (tt != null)
                            {
                                cam.ShowTooltip(false);
                            }
                        }
                    }
                }

                if (releaseActivePresses && s_UiCamMouseField != null)
                {
                    UICamera.MouseOrTouch[] mice = s_UiCamMouseField.GetValue(null) as UICamera.MouseOrTouch[];
                    if (mice != null)
                    {
                        for (int i = 0; i < mice.Length; i++)
                        {
                            UICamera.MouseOrTouch mt = mice[i];
                            if (mt == null)
                            {
                                continue;
                            }
                            if (mt.pressStarted || mt.pressed != null || mt.dragged != null || mt.dragStarted || mt.touchBegan)
                            {
                                GameObject pressedGo = mt.pressed;
                                mt.pressStarted = false;
                                mt.dragStarted = false;
                                mt.touchBegan = false;
                                mt.pressed = null;
                                mt.dragged = null;
                                mt.current = null;
                                if (pressedGo != null)
                                {
                                    string evt = (i == 0) ? "OnPress" : ((i == 1) ? "OnRightPress" : "OnOtherPress");
                                    UICamera.Notify(pressedGo, evt, false);
                                }
                            }
                        }
                    }
                    UICamera.isDragging = false;
                }
            }
            catch
            {
            }
        }

        private static void ClearPlayerDragStates()
        {
            try
            {
                Player p = GameState.PlayerCharacter;
                if (p != null)
                {
                    if (s_PlayerIsSelectingField != null)
                    {
                        object selObj = s_PlayerIsSelectingField.GetValue(p);
                        if (selObj is bool && (bool)selObj)
                        {
                            s_PlayerIsSelectingField.SetValue(p, false);
                        }
                    }
                    if (p.RotatingFormation)
                    {
                        p.RotatingFormation = false;
                    }
                }
                if (Player.MouseFollowActive)
                {
                    Player.MouseFollowActive = false;
                }
            }
            catch
            {
            }
        }

        private static void ClearResidualGameInput()
        {
            try
            {
                ClearGameInputStatics();
                ClearPlayerDragStates();
                ClearNguiHoverAndTooltips(true);
                GameInput.HandleAllClicks();
                GameInput.HandleAllKeys();
                GameCursor.UiCursor = GameCursor.CursorType.Normal;
                GameCursor.DesiredCursor = GameCursor.CursorType.Normal;
                GameCursor.CharacterUnderCursor = null;
                GameCursor.GenericUnderCursor = null;
            }
            catch
            {
            }
        }

        private static void SyncTimeScaleSafe()
        {
            try
            {
                if (!GameState.IsLoading && TimeController.Instance != null)
                {
                    TimeController.Instance.UpdateTimeScale();
                }
            }
            catch
            {
            }
        }

        private static void OpenControlPanelFromGui()
        {
            // Pure static field writes only (100% render-safe inside OnGUI!)
            s_ShowPanel = true;
            s_ShowNoticeFast = false;
            s_IsModalOpenFast = true;
            s_ReleaseCooldownActive = false;
            s_BlockGameInputFast = true;
            s_BlockPointerFast = true;
            s_PendingSyncPause = true;
        }

        private static void CloseControlPanelFromGui()
        {
            // Pure static field writes only (100% render-safe inside OnGUI!)
            s_ShowPanel = false;
            s_IsModalOpenFast = false;
            s_ModalPausingGameFast = false;
            ArmReleaseCooldown();
            s_PendingSyncPause = true;
        }

        private static void OpenControlPanelFromUpdate()
        {
            s_ShowPanel = true;
            s_ReleaseCooldownActive = false;
            RefreshFastFlags();
            ClearResidualGameInput();
            SyncTimeScaleSafe();
        }

        private static void CloseControlPanelFromUpdate()
        {
            s_ShowPanel = false;
            ArmReleaseCooldown();
            RefreshFastFlags();
            ClearResidualGameInput();
            SyncTimeScaleSafe();
        }

        /// <summary>
        /// Executes all heavy scene/font/localization/config actions queued from OnGUI()
        /// strictly inside MonoBehaviour.Update() (never during OnGUI / Camera.Render / SceneCulling).
        /// </summary>
        public static void ProcessPendingActions()
        {
            if (!s_PendingSyncPause && !s_HasPendingHeavyAction)
            {
                return;
            }

            if (s_PendingSyncPause)
            {
                s_PendingSyncPause = false;
                RefreshFastFlags();
                if (s_BlockGameInputFast)
                {
                    ClearResidualGameInput();
                }
                SyncTimeScaleSafe();
            }

            if (!s_HasPendingHeavyAction)
            {
                return;
            }

            // Defer heavy scene/mesh/font/localization sweeps while a scene transition is actively loading.
            if (ModRuntime.IsGameLoadingSafe())
            {
                return;
            }

            s_HasPendingHeavyAction = false;

            if (s_PendingFirstRunApply)
            {
                s_PendingFirstRunApply = false;
                LocalizationMode mode = s_PendingFirstRunMode;
                string fontId = s_PendingFirstRunFont;

                ConfigManager.FirstRunDone = true;
                ConfigManager.Mode = mode;
                if (mode != LocalizationMode.EN)
                {
                    ConfigManager.LastVietnameseMode = mode;
                }
                ConfigManager.Font = fontId;
                ConfigManager.Save();

                LocalizationPatches.RefreshLiveLocalization();
                FontManager.ApplyActiveFontLive();
                LocalizationPatches.RefreshShipNameGenerators();
                ShowToast("Đã lưu cài đặt: " + ConfigManager.GetModeDisplayName(ConfigManager.Mode));
            }

            if (s_HasPendingModeChange)
            {
                s_HasPendingModeChange = false;
                LocalizationMode mode = s_PendingMode;
                bool saveCfg = s_PendingModeSaveConfig;
                s_PendingModeSaveConfig = false;
                ModRuntime.ApplyModeChange(mode, saveCfg, true);
            }

            if (!string.IsNullOrEmpty(s_PendingFontId))
            {
                string fontId = s_PendingFontId;
                s_PendingFontId = null;
                ModRuntime.ApplyFontChange(fontId, false, true);
            }

            if (!string.IsNullOrEmpty(s_PendingScaleResetFontId))
            {
                string fontId = s_PendingScaleResetFontId;
                s_PendingScaleResetFontId = null;
                float defScale = ConfigManager.GetDefaultScaleForFont(fontId);
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
                ConfigManager.SetScaleForFont(fontId, defScale);
                FontManager.ApplyActiveFontLive();
                ShowToast(string.Format(CultureInfo.InvariantCulture, "Đặt lại cỡ chữ: {0:0.00}x", defScale));
            }

            if (s_PendingHotReload)
            {
                s_PendingHotReload = false;
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
                s_PendingScaleResetFontId = null;
                ModRuntime.HotReloadAll();
            }

            if (s_PendingSaveConfig)
            {
                s_PendingSaveConfig = false;
                FontPackInfo activePack = FontManager.GetActivePack();
                if (s_PendingScaleValue > 0f && activePack != null)
                {
                    ConfigManager.SetScaleForFont(activePack.Id, s_PendingScaleValue);
                    s_PendingScaleValue = -1f;
                    s_PendingScaleChangeTime = -1f;
                    FontManager.ApplyActiveFontLive();
                }
                ConfigManager.FirstRunDone = true;
                ConfigManager.Save();
                ShowToast("Đã lưu cấu hình vào PoE2VietHoa/config.ini");
            }

            RefreshFastFlags();
        }

        private static bool IsTextInputFocused()
        {
            if (UICamera.inputHasFocus)
            {
                return true;
            }
            try
            {
                EventSystem es = EventSystem.current;
                if (es != null && es.currentSelectedGameObject != null)
                {
                    TMP_InputField tmpInput = es.currentSelectedGameObject.GetComponent<TMP_InputField>();
                    if (tmpInput != null && tmpInput.isFocused)
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        public static void HandleHotkeys()
        {
            TickReleaseCooldown();

            // Flush debounced font scale slider change cleanly in Update() once user stops dragging
            if (s_PendingScaleValue > 0f && s_PendingScaleChangeTime > 0f &&
                (Time.unscaledTime - s_PendingScaleChangeTime) >= 0.25f &&
                !Input.GetMouseButton(0) && !ModRuntime.IsGameLoadingSafe())
            {
                FontPackInfo active = FontManager.GetActivePack();
                if (active != null)
                {
                    ConfigManager.SetScaleForFont(active.Id, s_PendingScaleValue);
                    FontManager.ApplyActiveFontLive();
                }
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
            }

            if (ConfigManager.ToggleMenuChord.IsTriggered())
            {
                if (s_ShowPanel)
                {
                    CloseControlPanelFromUpdate();
                }
                else
                {
                    OpenControlPanelFromUpdate();
                }
                return;
            }

            if (s_IsModalOpenFast && Input.GetKeyDown(KeyCode.Escape))
            {
                if (s_ShowPanel)
                {
                    CloseControlPanelFromUpdate();
                    return;
                }
                if (s_ShowFirstRunFast)
                {
                    s_FirstRunDismissedThisSession = true;
                    ArmReleaseCooldown();
                    RefreshFastFlags();
                    ClearResidualGameInput();
                    SyncTimeScaleSafe();
                    return;
                }
            }

            if (s_BlockGameInputFast)
            {
                ClearResidualGameInput();
                return;
            }

            // Check hotkey trigger FIRST so EventSystem.current + GetComponent<TMP_InputField>()
            // NEVER runs during normal gameplay or World Map sailing!
            if (ConfigManager.QuickToggleChord.IsTriggered())
            {
                if (IsTextInputFocused())
                {
                    return;
                }
                LocalizationMode next = (ConfigManager.Mode == LocalizationMode.EN)
                    ? ConfigManager.LastVietnameseMode
                    : LocalizationMode.EN;
                if (ModRuntime.IsGameLoadingSafe())
                {
                    s_PendingMode = next;
                    s_PendingModeSaveConfig = true;
                    s_HasPendingModeChange = true;
                    s_HasPendingHeavyAction = true;
                }
                else
                {
                    ModRuntime.ApplyModeChange(next, true, true);
                }
                return;
            }

            if (ConfigManager.ReloadChord.IsTriggered())
            {
                if (IsTextInputFocused())
                {
                    return;
                }
                if (ModRuntime.IsGameLoadingSafe())
                {
                    s_PendingHotReload = true;
                    s_HasPendingHeavyAction = true;
                }
                else
                {
                    ModRuntime.HotReloadAll();
                }
            }
        }

        private static bool IsCleanMainMenu()
        {
            try
            {
                if (!UIMainMenuManager.InMainMenu || GameState.IsLoading)
                {
                    return false;
                }
                if (UIMainMenuManager.Instance == null || !UIMainMenuManager.Instance.IsMenuActive())
                {
                    return false;
                }
                if (UIWindowManager.AnyWindowShowing())
                {
                    return false;
                }
                if (FadeManager.Instance != null && FadeManager.Instance.IsFadeActive())
                {
                    return false;
                }
                if (UIMainMenuManager.Instance.m_Credits != null &&
                    UIMainMenuManager.Instance.m_Credits.GetCreditsState() != Credits.CreditsState.NotPlaying)
                {
                    return false;
                }
                if (UICharacterCreationManager.Instance != null &&
                    UICharacterCreationManager.Instance.WindowActive())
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

        private static bool ShouldShowFirstRunPicker()
        {
            return !ConfigManager.FirstRunDone && !s_FirstRunDismissedThisSession && !s_ShowPanel && IsCleanMainMenu();
        }

        private static Rect GetMainMenuNoticeRect()
        {
            float width = Mathf.Min(Screen.width - 40f, 540f);
            float height = 28f;
            return new Rect((Screen.width - width) * 0.5f, Screen.height - height - 10f, width, height);
        }

        private static void ConsumeModalGuiEvent()
        {
            Event ev = Event.current;
            if (ev == null)
            {
                return;
            }
            EventType t = ev.type;
            if (t == EventType.MouseDown || t == EventType.MouseUp || t == EventType.MouseDrag ||
                t == EventType.ScrollWheel || t == EventType.KeyDown || t == EventType.KeyUp)
            {
                ev.Use();
            }
        }

        private static void ConsumeNoticeGuiEvent(Rect rect)
        {
            Event ev = Event.current;
            if (ev == null)
            {
                return;
            }
            EventType t = ev.type;
            if ((t == EventType.MouseDown || t == EventType.MouseUp || t == EventType.MouseDrag || t == EventType.ScrollWheel) &&
                rect.Contains(ev.mousePosition))
            {
                ev.Use();
            }
        }

        public static void Draw()
        {
            GUI.depth = -1000;
            EnsureStyles();

            if (s_ShowFirstRunFast)
            {
                DrawFirstRunPicker();
            }
            else if (s_ShowPanel)
            {
                DrawControlPanel();
            }
            else if (s_ShowNoticeFast)
            {
                DrawMainMenuNotice();
            }

            if (!string.IsNullOrEmpty(s_ToastText))
            {
                if (Time.unscaledTime <= s_ToastExpireTime)
                {
                    DrawToast();
                }
                else
                {
                    s_ToastText = null;
                }
            }
        }

        private static void DrawMainMenuNotice()
        {
            const string noticeText = "Việt Hóa bởi AI — Hiệu chỉnh bởi VNT93 • Ctrl+F10: Tùy chọn";
            Rect rect = GetMainMenuNoticeRect();

            Event ev = Event.current;
            if (ev != null)
            {
                if (ev.type == EventType.MouseDown && rect.Contains(ev.mousePosition))
                {
                    s_NoticePressActive = true;
                    s_BlockPointerFast = true;
                }
                else if (ev.type == EventType.MouseUp && s_NoticePressActive)
                {
                    s_NoticePressActive = false;
                    ArmReleaseCooldown();
                }
            }

            DrawBorderedBox(rect, s_TexNoticeBg, s_TexBorderBronze, 1f);
            if (GUI.Button(rect, noticeText, s_NoticeStyle))
            {
                s_NoticePressActive = false;
                OpenControlPanelFromGui();
            }
            ConsumeNoticeGuiEvent(rect);
        }

        private static void DrawToast()
        {
            float width = Mathf.Min(Screen.width - 40f, 540f);
            float height = 34f;
            Rect rect = new Rect((Screen.width - width) * 0.5f, 18f, width, height);
            DrawBorderedBox(rect, s_TexHeaderBg, s_TexBorderBronze, 1.5f);
            GUI.Label(rect, s_ToastText, s_ToastStyle);
        }

        private static void DrawFirstRunPicker()
        {
            if (!s_FirstRunDefaultsSeeded)
            {
                s_FirstRunDefaultsSeeded = true;
                s_FirstRunSelectedMode = ConfigManager.Mode;
                FontPackInfo active = FontManager.GetActivePack();
                s_FirstRunSelectedFont = active != null ? active.Id : ConfigManager.DefaultFontId;
            }

            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), s_TexBackdrop);

            float w = Mathf.Min(Screen.width - 40f, 660f);
            float h = Mathf.Min(Screen.height - 40f, 510f);
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            DrawBorderedBox(win, s_TexPanelBg, s_TexBorderBronze, 2f);
            GUI.DrawTexture(new Rect(win.x + 2f, win.y + 2f, win.width - 4f, 66f), s_TexHeaderBg);

            GUI.Label(new Rect(win.x + 16f, win.y + 10f, win.width - 32f, 28f),
                "PILLARS OF ETERNITY II: DEADFIRE — VIỆT HÓA (VNT93)", s_TitleStyle);
            GUI.Label(new Rect(win.x + 16f, win.y + 38f, win.width - 32f, 24f),
                "Chọn chế độ ngôn ngữ & phông chữ cho lần đầu chạy (đổi lại bất kỳ lúc nào bằng Ctrl + F10)", s_SubtitleStyle);

            float y = win.y + 80f;
            float pad = 20f;
            float innerW = win.width - pad * 2f;

            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "1. Chế độ Việt hóa:", s_SectionStyle);
            y += 26f;

            float modeBtnW = (innerW - 16f) / 3f;
            if (DrawSelectableButton(new Rect(win.x + pad, y, modeBtnW, 38f), "TIẾNG VIỆT 100", s_FirstRunSelectedMode == LocalizationMode.VI100))
            {
                s_FirstRunSelectedMode = LocalizationMode.VI100;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + modeBtnW + 8f, y, modeBtnW, 38f), "TIẾNG VIỆT 50", s_FirstRunSelectedMode == LocalizationMode.VI50))
            {
                s_FirstRunSelectedMode = LocalizationMode.VI50;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + (modeBtnW + 8f) * 2f, y, modeBtnW, 38f), "ENGLISH (Gốc)", s_FirstRunSelectedMode == LocalizationMode.EN))
            {
                s_FirstRunSelectedMode = LocalizationMode.EN;
            }
            y += 44f;

            string modeDesc;
            if (s_FirstRunSelectedMode == LocalizationMode.VI100)
                modeDesc = "Việt hóa trọn vẹn 100%: cốt truyện, hội thoại, Lớp/Đa lớp, kỹ năng, trang bị, hải chiến, địa danh & bách khoa Deadfire bằng tiếng Việt hiện đại.";
            else if (s_FirstRunSelectedMode == LocalizationMode.VI50)
                modeDesc = "Việt hóa tự nhiên hội thoại & cốt truyện; giữ nguyên tiếng Anh tên Lớp, Đa lớp, Kỹ năng, Trang bị, Địa danh, Hải chiến & Đánh Theo Lượt để tiện tra Wiki.";
            else
                modeDesc = "Hiển thị nguyên bản tiếng Anh (không sửa file gốc của game; nhấn F9 bất kỳ lúc nào để bật lại tiếng Việt).";
            GUI.Label(new Rect(win.x + pad, y, innerW, 42f), modeDesc, s_MutedStyle);
            y += 50f;

            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "2. Phông chữ hiển thị (TextMeshPro SDF 2048x2048):", s_SectionStyle);
            y += 26f;

            IList<FontPackInfo> packs = FontManager.AvailablePacks;
            if (packs.Count > 0)
            {
                int shown = Math.Min(packs.Count, 2);
                float fontBtnW = (innerW - 8f * (shown - 1)) / shown;
                for (int i = 0; i < shown; i++)
                {
                    FontPackInfo p = packs[i];
                    bool isSel = string.Equals(s_FirstRunSelectedFont, p.Id, StringComparison.OrdinalIgnoreCase);
                    string caption = string.Equals(p.Id, ConfigManager.PackIdEspinosa, StringComparison.OrdinalIgnoreCase)
                        ? "Espinosa Nova gốc Việt hóa"
                        : p.DisplayName;
                    if (DrawSelectableButton(new Rect(win.x + pad + i * (fontBtnW + 8f), y, fontBtnW, 38f), caption, isSel))
                    {
                        s_FirstRunSelectedFont = p.Id;
                    }
                }
                y += 44f;

                FontPackInfo selPack = FontManager.GetPackById(s_FirstRunSelectedFont);
                string fontDesc = (selPack != null && !string.IsNullOrEmpty(selPack.Description))
                    ? selPack.Description
                    : "Phông chữ TMP SDF có đầy đủ 134 ký tự tiếng Việt chuẩn NFC.";
                GUI.Label(new Rect(win.x + pad, y, innerW, 44f), fontDesc, s_MutedStyle);
            }

            GUI.Label(new Rect(win.x + pad, win.y + win.height - 96f, innerW, 26f),
                "Phím tắt nhanh: Ctrl + F10 (Bảng tùy chọn) • F9 (Bật/Tắt nhanh EN/VI) • F11 (Tải lại bản dịch)", s_MutedStyle);

            float applyW = 240f;
            if (GUI.Button(new Rect(win.x + (win.width - applyW) * 0.5f, win.y + win.height - 58f, applyW, 40f),
                "Áp dụng & Lưu", s_SelectedButtonStyle))
            {
                // Strictly defer heavy localization/font/save work out of OnGUI() into Update()
                s_PendingFirstRunMode = s_FirstRunSelectedMode;
                s_PendingFirstRunFont = s_FirstRunSelectedFont;
                s_PendingFirstRunApply = true;
                s_HasPendingHeavyAction = true;
                s_FirstRunDismissedThisSession = true;
                s_ShowFirstRunFast = false;
                s_IsModalOpenFast = false;
                s_ModalPausingGameFast = false;
                ArmReleaseCooldown();
                s_PendingSyncPause = true;
            }

            ConsumeModalGuiEvent();
        }

        private static void DrawControlPanel()
        {
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), s_TexBackdrop);

            float w = Mathf.Min(Screen.width - 40f, 680f);
            float h = Mathf.Min(Screen.height - 40f, 520f);
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

            DrawBorderedBox(win, s_TexPanelBg, s_TexBorderBronze, 2f);
            GUI.DrawTexture(new Rect(win.x + 2f, win.y + 2f, win.width - 4f, 58f), s_TexHeaderBg);

            GUI.Label(new Rect(win.x + 16f, win.y + 8f, win.width - 90f, 26f),
                "TÙY CHỌN VIỆT HÓA — PILLARS OF ETERNITY II: DEADFIRE", s_TitleStyle);
            GUI.Label(new Rect(win.x + 16f, win.y + 34f, win.width - 90f, 20f),
                "Dịch bởi AI — Hiệu chỉnh bởi VNT93 • Bản dịch hoàn toàn miễn phí", s_SubtitleStyle);

            if (GUI.Button(new Rect(win.x + win.width - 78f, win.y + 14f, 62f, 30f), "Đóng", s_ButtonStyle))
            {
                CloseControlPanelFromGui();
                ConsumeModalGuiEvent();
                return;
            }

            float pad = 20f;
            float innerW = win.width - pad * 2f;
            float y = win.y + 72f;

            // 1. Mode selector (strictly queued to Update())
            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "Chế độ ngôn ngữ (đổi trực tiếp trong game):", s_SectionStyle);
            y += 26f;

            LocalizationMode shownMode = s_HasPendingModeChange ? s_PendingMode : ConfigManager.Mode;
            float modeBtnW = (innerW - 16f) / 3f;
            if (DrawSelectableButton(new Rect(win.x + pad, y, modeBtnW, 34f), "TIẾNG VIỆT 100", shownMode == LocalizationMode.VI100))
            {
                s_PendingMode = LocalizationMode.VI100;
                s_PendingModeSaveConfig = false;
                s_HasPendingModeChange = true;
                s_HasPendingHeavyAction = true;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + modeBtnW + 8f, y, modeBtnW, 34f), "TIẾNG VIỆT 50", shownMode == LocalizationMode.VI50))
            {
                s_PendingMode = LocalizationMode.VI50;
                s_PendingModeSaveConfig = false;
                s_HasPendingModeChange = true;
                s_HasPendingHeavyAction = true;
            }
            if (DrawSelectableButton(new Rect(win.x + pad + (modeBtnW + 8f) * 2f, y, modeBtnW, 34f), "ENGLISH (Gốc)", shownMode == LocalizationMode.EN))
            {
                s_PendingMode = LocalizationMode.EN;
                s_PendingModeSaveConfig = false;
                s_HasPendingModeChange = true;
                s_HasPendingHeavyAction = true;
            }
            y += 46f;

            // 2. Font pack selector (2 pre-baked TMP SDF packs, strictly queued to Update())
            GUI.Label(new Rect(win.x + pad, y, innerW, 22f), "Gói phông chữ TextMeshPro SDF (2048x2048):", s_SectionStyle);
            y += 26f;

            IList<FontPackInfo> packs = FontManager.AvailablePacks;
            FontPackInfo activePack = !string.IsNullOrEmpty(s_PendingFontId)
                ? FontManager.GetPackById(s_PendingFontId)
                : FontManager.GetActivePack();
            float fontBtnW = (innerW - 8f) / 2f;
            for (int i = 0; i < Math.Min(packs.Count, 2); i++)
            {
                FontPackInfo p = packs[i];
                bool isSel = activePack != null && string.Equals(activePack.Id, p.Id, StringComparison.OrdinalIgnoreCase);
                if (DrawSelectableButton(new Rect(win.x + pad + i * (fontBtnW + 8f), y, fontBtnW, 36f), p.DisplayName, isSel))
                {
                    s_PendingFontId = p.Id;
                    s_HasPendingHeavyAction = true;
                    s_PendingScaleValue = -1f;
                    s_PendingScaleChangeTime = -1f;
                    s_PendingScaleResetFontId = null;
                    activePack = p;
                }
            }
            y += 42f;

            string activeDesc = (activePack != null && !string.IsNullOrEmpty(activePack.Description))
                ? activePack.Description
                : string.Empty;
            GUI.Label(new Rect(win.x + pad, y, innerW, 38f), activeDesc, s_MutedStyle);
            y += 44f;

            // 3. Live font scale slider (debounced + reset strictly queued to Update())
            string activeId = activePack != null ? activePack.Id : ConfigManager.DefaultFontId;
            float currentScale = !string.IsNullOrEmpty(s_PendingScaleResetFontId) &&
                                 string.Equals(s_PendingScaleResetFontId, activeId, StringComparison.OrdinalIgnoreCase)
                ? ConfigManager.GetDefaultScaleForFont(activeId)
                : (s_PendingScaleValue > 0f ? s_PendingScaleValue : ConfigManager.GetScaleForFont(activeId));

            GUI.Label(new Rect(win.x + pad, y, innerW - 120f, 22f),
                string.Format(CultureInfo.InvariantCulture, "Tỷ lệ cỡ chữ ({0}): {1:0.00}x",
                    activePack != null ? activePack.DisplayName : activeId, currentScale),
                s_SectionStyle);

            if (GUI.Button(new Rect(win.x + pad + innerW - 110f, y - 2f, 110f, 24f), "Mặc định", s_ButtonStyle))
            {
                s_PendingScaleValue = -1f;
                s_PendingScaleChangeTime = -1f;
                s_PendingScaleResetFontId = activeId;
                s_HasPendingHeavyAction = true;
            }
            y += 28f;

            float sliderVal = GUI.HorizontalSlider(new Rect(win.x + pad, y, innerW, 20f), currentScale, 0.70f, 1.30f);
            float rounded = (float)Math.Round(sliderVal, 2);
            if (Math.Abs(rounded - currentScale) >= 0.01f)
            {
                s_PendingScaleResetFontId = null;
                s_PendingScaleValue = rounded;
                s_PendingScaleChangeTime = Time.unscaledTime;
            }
            y += 28f;

            // 4. Notice toggle
            bool showNotice = GUI.Toggle(new Rect(win.x + pad, y, innerW, 24f), ConfigManager.ShowMenuNotice,
                "  Hiện dòng thông báo VNT93 ở Menu chính", s_BodyStyle);
            if (showNotice != ConfigManager.ShowMenuNotice)
            {
                ConfigManager.ShowMenuNotice = showNotice;
            }
            y += 32f;

            // 5. Shortcut legend & data status
            Rect infoBox = new Rect(win.x + pad, y, innerW, 66f);
            DrawBorderedBox(infoBox, s_TexCardBg, s_TexBorderBronze, 1f);
            GUI.Label(new Rect(infoBox.x + 10f, infoBox.y + 6f, infoBox.width - 20f, 24f),
                string.Format("Phím tắt: {0} (Mở/Đóng bảng) • {1} (Đổi nhanh EN/VI) • {2} (Tải lại) • ESC (Đóng)",
                    ConfigManager.ToggleMenuKeyRaw, ConfigManager.QuickToggleKeyRaw, ConfigManager.ReloadKeyRaw),
                s_MutedStyle);

            string statsLine = TranslationStore.IsLoaded
                ? string.Format("Dữ liệu: {0} bảng • {1} chuỗi • {2} credits • TacticalFixup={3} [{4}]",
                    TranslationStore.TableCount, TranslationStore.TotalEntryCount,
                    TranslationStore.CreditCount, TranslationStore.TacticalFixupsApplied ? "OK" : "N/A",
                    TranslationStore.BuildTag)
                : ("Chưa nạp được poe2_viethoa.pvh: " + (TranslationStore.LastError ?? "Không rõ"));
            GUI.Label(new Rect(infoBox.x + 10f, infoBox.y + 34f, infoBox.width - 20f, 24f), statsLine, s_MutedStyle);

            // 6. Action buttons footer (strictly queued to Update())
            float btnY = win.y + win.height - 48f;
            float btnW = (innerW - 16f) / 3f;
            if (GUI.Button(new Rect(win.x + pad, btnY, btnW, 34f), "Tải lại bản dịch (F11)", s_ButtonStyle))
            {
                s_PendingHotReload = true;
                s_HasPendingHeavyAction = true;
            }
            if (GUI.Button(new Rect(win.x + pad + btnW + 8f, btnY, btnW, 34f), "Lưu cấu hình", s_SelectedButtonStyle))
            {
                s_PendingSaveConfig = true;
                s_HasPendingHeavyAction = true;
            }
            if (GUI.Button(new Rect(win.x + pad + (btnW + 8f) * 2f, btnY, btnW, 34f), "Đóng (ESC)", s_ButtonStyle))
            {
                CloseControlPanelFromGui();
            }

            ConsumeModalGuiEvent();
        }

        private static bool DrawSelectableButton(Rect rect, string text, bool selected)
        {
            return GUI.Button(rect, text, selected ? s_SelectedButtonStyle : s_ButtonStyle);
        }

        private static void DrawBorderedBox(Rect rect, Texture2D fill, Texture2D border, float borderThickness)
        {
            GUI.DrawTexture(rect, border);
            Rect inner = new Rect(
                rect.x + borderThickness,
                rect.y + borderThickness,
                rect.width - borderThickness * 2f,
                rect.height - borderThickness * 2f
            );
            GUI.DrawTexture(inner, fill);
        }

        private static void EnsureStyles()
        {
            Font rawFont = FontManager.GetOverlayFont();
            Font rawBoldFont = FontManager.GetOverlayBoldFont();

            // Fast path: avoid calling RequestCharactersInTexture() inside every OnGUI event!
            // Compare against raw requested fonts so an unusable font doesn't re-trigger every frame.
            if (s_StylesReady && s_LastRequestedFont == rawFont && s_LastRequestedBoldFont == rawBoldFont && s_TexPanelBg != null)
            {
                return;
            }

            Font desiredFont = rawFont;
            Font desiredBoldFont = rawBoldFont;
            if (desiredFont != null && !FontManager.IsUsableDynamicFont(desiredFont))
            {
                desiredFont = null;
            }
            if (desiredBoldFont != null && !FontManager.IsUsableDynamicFont(desiredBoldFont))
            {
                desiredBoldFont = null;
            }

            s_StylesReady = true;
            s_LastRequestedFont = rawFont;
            s_LastRequestedBoldFont = rawBoldFont;

            if (s_TexBackdrop == null) s_TexBackdrop = MakeSolidTex(new Color(0.03f, 0.04f, 0.05f, 0.74f));
            if (s_TexPanelBg == null) s_TexPanelBg = MakeSolidTex(new Color(0.11f, 0.13f, 0.15f, 0.96f));
            if (s_TexHeaderBg == null) s_TexHeaderBg = MakeSolidTex(new Color(0.15f, 0.18f, 0.21f, 0.98f));
            if (s_TexCardBg == null) s_TexCardBg = MakeSolidTex(new Color(0.08f, 0.10f, 0.12f, 0.92f));
            if (s_TexCardSelectedBg == null) s_TexCardSelectedBg = MakeSolidTex(new Color(0.16f, 0.36f, 0.42f, 0.98f));
            if (s_TexBorderBronze == null) s_TexBorderBronze = MakeSolidTex(new Color(0.68f, 0.54f, 0.29f, 0.95f));
            if (s_TexButtonNormal == null) s_TexButtonNormal = MakeSolidTex(new Color(0.17f, 0.20f, 0.23f, 0.95f));
            if (s_TexButtonHover == null) s_TexButtonHover = MakeSolidTex(new Color(0.24f, 0.29f, 0.34f, 0.98f));
            if (s_TexButtonActive == null) s_TexButtonActive = MakeSolidTex(new Color(0.22f, 0.44f, 0.50f, 1.0f));
            if (s_TexNoticeBg == null) s_TexNoticeBg = MakeSolidTex(new Color(0.08f, 0.10f, 0.12f, 0.84f));

            Color parchmentText = new Color(0.95f, 0.92f, 0.83f, 1f);
            Color goldAccent = new Color(0.96f, 0.80f, 0.44f, 1f);
            Color mutedParchment = new Color(0.78f, 0.78f, 0.72f, 1f);

            // Use FontStyle.Normal when a dedicated Bold dynamic font is assigned (prevents double-bold blur)
            Font headerFont = desiredBoldFont != null ? desiredBoldFont : desiredFont;
            FontStyle headerStyle = desiredBoldFont != null ? FontStyle.Normal : FontStyle.Bold;

            s_TitleStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_TitleStyle.font = headerFont;
            s_TitleStyle.fontSize = 15;
            s_TitleStyle.fontStyle = headerStyle;
            s_TitleStyle.normal.textColor = goldAccent;
            s_TitleStyle.alignment = TextAnchor.MiddleLeft;

            s_SubtitleStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_SubtitleStyle.font = desiredFont;
            s_SubtitleStyle.fontSize = 12;
            s_SubtitleStyle.normal.textColor = mutedParchment;
            s_SubtitleStyle.alignment = TextAnchor.MiddleLeft;

            s_SectionStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_SectionStyle.font = headerFont;
            s_SectionStyle.fontSize = 13;
            s_SectionStyle.fontStyle = headerStyle;
            s_SectionStyle.normal.textColor = parchmentText;

            s_BodyStyle = new GUIStyle(GUI.skin.toggle);
            if (desiredFont != null) s_BodyStyle.font = desiredFont;
            s_BodyStyle.fontSize = 13;
            s_BodyStyle.normal.textColor = parchmentText;
            s_BodyStyle.onNormal.textColor = goldAccent;
            s_BodyStyle.hover.textColor = goldAccent;
            s_BodyStyle.onHover.textColor = goldAccent;

            s_MutedStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_MutedStyle.font = desiredFont;
            s_MutedStyle.fontSize = 12;
            s_MutedStyle.wordWrap = true;
            s_MutedStyle.normal.textColor = mutedParchment;

            s_ButtonStyle = new GUIStyle(GUI.skin.button);
            if (desiredFont != null) s_ButtonStyle.font = desiredFont;
            s_ButtonStyle.fontSize = 13;
            s_ButtonStyle.alignment = TextAnchor.MiddleCenter;
            s_ButtonStyle.normal.background = s_TexButtonNormal;
            s_ButtonStyle.normal.textColor = parchmentText;
            s_ButtonStyle.hover.background = s_TexButtonHover;
            s_ButtonStyle.hover.textColor = Color.white;
            s_ButtonStyle.active.background = s_TexButtonActive;
            s_ButtonStyle.active.textColor = Color.white;

            s_SelectedButtonStyle = new GUIStyle(s_ButtonStyle);
            if (headerFont != null) s_SelectedButtonStyle.font = headerFont;
            s_SelectedButtonStyle.fontStyle = headerStyle;
            s_SelectedButtonStyle.normal.background = s_TexCardSelectedBg;
            s_SelectedButtonStyle.normal.textColor = Color.white;
            s_SelectedButtonStyle.hover.background = s_TexButtonActive;
            s_SelectedButtonStyle.hover.textColor = Color.white;

            s_NoticeStyle = new GUIStyle(GUI.skin.label);
            if (desiredFont != null) s_NoticeStyle.font = desiredFont;
            s_NoticeStyle.fontSize = 12;
            s_NoticeStyle.alignment = TextAnchor.MiddleCenter;
            s_NoticeStyle.normal.textColor = parchmentText;
            s_NoticeStyle.hover.textColor = goldAccent;

            s_ToastStyle = new GUIStyle(GUI.skin.label);
            if (headerFont != null) s_ToastStyle.font = headerFont;
            s_ToastStyle.fontSize = 13;
            s_ToastStyle.fontStyle = headerStyle;
            s_ToastStyle.alignment = TextAnchor.MiddleCenter;
            s_ToastStyle.normal.textColor = goldAccent;
        }

        private static Texture2D MakeSolidTex(Color c)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, c);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }
    }
}
