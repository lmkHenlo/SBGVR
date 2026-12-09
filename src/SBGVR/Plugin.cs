// SBGVR: Super Battle Golf fixes for UUVR.
// Copyright (c) 2026 lmkHenlo. Licensed under the GNU GPL v3.0 or later; see LICENSE.

using System;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SBGVR
{
    [BepInPlugin(Guid, Name, Version)]
    [BepInDependency(UuvrGuid, BepInDependency.DependencyFlags.HardDependency)]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "com.sbgvr";
        public const string Name = "SBGVR";
        public const string Version = "1.6.0";

        /// <summary>UUVR's BepInEx plugin ID (the Unity 2020+ Mono build).</summary>
        internal const string UuvrGuid = "raicuparta.uuvr-modern";

        internal static ManualLogSource Log;
        internal static Harmony Harmony;

        private void Awake()
        {
            Log = Logger;
            Settings.Bind(Config);
            Harmony = new Harmony(Guid);

            // One persistent object for SBGVR's own components.
            var host = new GameObject("SBGVR");
            host.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(host);
            host.AddComponent<VrStateTracker>();

            Patch("Screen shake", typeof(Comfort.ScreenShakePatches));
            Patch("Impact and flash frames, CRT effect, menu blur", typeof(Comfort.ScreenEffectPatches));
            Patch("Camera transitions", typeof(Comfort.CameraTransitionPatches));
            const string cameraDistance = "Camera distance in VR";
            const string cameraDistanceSlider = cameraDistance + ": settings slider";
            if (!Patch(cameraDistance, typeof(View.CameraDistancePatches)))
                Skipped(cameraDistanceSlider, cameraDistance);
            else if (Patch(cameraDistanceSlider, typeof(View.CameraDistanceSliderPatches)))
                Add(host, cameraDistanceSlider + ": Camera Distance", typeof(View.CameraDistanceSlider));
            Patch("Smoke bomb frame kept off the floating screen", typeof(Rendering.StealthFramePatches));
            // The view lock works without the zoom; only the zoom (and the HUD and floating screen kept from it)
            // needs the patch.
            View.RailgunScopeZoom.ZoomAvailable = Patch("Railgun scope zoom", typeof(View.RailgunScopeZoomPatches));
            Add(host, "Railgun scope view lock, HUD and floating screen", typeof(View.RailgunScopeZoom));
            View.RailgunThirdPersonPatches.Applied = Patch("Railgun aims in third person", typeof(View.RailgunThirdPersonPatches));
            if (Patch("Ambient occlusion for each eye", typeof(Rendering.AmbientOcclusionEyePatches)))
                Rendering.AmbientOcclusionEyePatches.Verify();
            Patch("Ambient occlusion", typeof(Rendering.AmbientOcclusionPatches));
            if (Patch("Full-view fades", typeof(Fades.FullViewFadePatches)))
                host.AddComponent<Fades.FullViewFade>();
            // Everything drawn in the world through WorldMarker. Each part stands on its own, so a game update that
            // moves one patch's target turns off only that part; only the view angle refines the icon patch.
            Hud.WorldMarker.Initialize();
            Hud.MarkerOcclusion.Initialize();
            Hud.AfterGameLayout.Register();
            if (Patch("World-space markers", typeof(Hud.MarkerPatches)))
                Patch("World-space markers: icons up to MarkerViewAngle", typeof(Hud.MarkerViewAnglePatches));
            else
                Skipped("World-space markers: icons up to MarkerViewAngle", "World-space markers");
            Add(host, "World-space reticles", typeof(Hud.WorldReticles));
            Hud.WorldReticles.WallAimPatchApplied = Patch("World-space reticles: wall aim point", typeof(Hud.WallAimPointPatches));
            Add(host, "Aim line", typeof(Hud.AimLine));
            Patch("World-space lock-on reticles, airhorn targets, timers and popups", typeof(Hud.MoreMarkerPatches));
            if (Patch("Menu lists clipped in VR", typeof(Hud.VrUiMaskPatches)))
                Add(host, "Menu lists clipped in VR: rectangle clips", typeof(Hud.VrUiMasks));
            else
                Skipped("Menu lists clipped in VR: rectangle clips", "Menu lists clipped in VR");
            Patch("UI particle effects in VR", typeof(Hud.UiParticlePatches));
            Add(host, "Main menu background", typeof(Comfort.MenuBackground));
            Add(host, "Controller layout in the main menu", typeof(Hud.MenuControlsPanel));
            Add(host, "Recenter key", typeof(Comfort.Recenter));
            if (Settings.MotionControls.Value)
            {
                EnableOpenXrControllers();
                Add(host, "Motion controls", typeof(Controls.MotionControls));
                // The icon set is swapped every frame anyway; the patch only saves the frame after a device switch.
                Patch("Meta Quest button prompts: on device switch", typeof(Hud.MetaButtonPromptPatches));
                Add(host, "Meta Quest button prompts", typeof(Hud.MetaButtonPrompts));
                // Each group of moments is patched on its own; without the Haptics component they do nothing.
                Add(host, "Haptics", typeof(Controls.Haptics));
                Patch("Haptics: swing hits", typeof(Controls.HapticSwingPatches));
                Patch("Haptics: gun shots", typeof(Controls.HapticWeaponPatches));
                Patch("Haptics: knockouts", typeof(Controls.HapticKnockoutPatches));
                Patch("Haptics: explosions and impacts", typeof(Controls.HapticExplosionPatches));
                Patch("Haptics: items, freezing, sinking a putt", typeof(Controls.HapticMomentPatches));
                if (Settings.MotionCamera.Value)
                {
                    Add(host, "Motion camera", typeof(Controls.MotionCamera));
                    Add(host, "Motion camera for weapons", typeof(Controls.WeaponMotionCamera));
                }
            }

            // Weapons aim along the controller (VR Controls.ControllerAiming) or, in first person, the head. While
            // neither applies, the patched methods read the game camera exactly as before.
            const string aiming = "Aiming with the controller or head";
            const string lockOn = aiming + ": rocket launcher and switcheroo lock-on";
            const string rocketLockOnScope = aiming + ": rocket launcher lock-on (scope)";
            const string switcherooLockOnScope = aiming + ": switcheroo lock-on (scope)";
            if (!Patch(aiming, typeof(Controls.ControllerAimPatches)))
            {
                Skipped(lockOn, aiming);
                Skipped(rocketLockOnScope, aiming);
                Skipped(switcherooLockOnScope, aiming);
            }
            else if (Patch(lockOn, typeof(Controls.ControllerAimLockOnPatches)))
            {
                Patch(rocketLockOnScope, typeof(Controls.ControllerAimLockOnPatches.RocketLauncherScope));
                Patch(switcherooLockOnScope, typeof(Controls.ControllerAimLockOnPatches.SwitcherooScope));
            }
            else
            {
                Skipped(rocketLockOnScope, lockOn);
                Skipped(switcherooLockOnScope, lockOn);
            }

            if (Patch("First person", typeof(View.FirstPersonPatches)))
            {
                Patch("First person: walking and aiming where you look", typeof(View.FirstPersonMovementPatches));
                Add(host, "First person toggle", typeof(View.FirstPersonView));
            }
            else
            {
                Skipped("First person: walking and aiming where you look", "First person");
                Skipped("First person toggle", "First person");
            }
            if (Settings.DiagnosticsEnabled.Value)
                Add(host, "Diagnostics", typeof(Diagnostics.VrDiagnostics));

            Log.LogInfo(Settings.DiagnosticsEnabled.Value
                ? $"{Name} {Version} loaded. Diagnostics are on: VR, camera and renderer details go to this log."
                : $"{Name} {Version} loaded.");
        }

        /// <summary>
        /// Gives UUVR's OpenXR loader the controller interaction profiles it starts without, so OpenXR reports
        /// controllers. Runs before UUVR starts VR (UUVR starts it from its first Start, after every plugin's
        /// Awake). Controllers don't work with OpenVR (a known issue).
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void EnableOpenXrControllers()
        {
            try
            {
                var profiles = UnityEngine.XR.OpenXR.Features.Interactions.ControllerProfiles.Enable();
                Log.LogInfo($"[ok] OpenXR controller profiles: {string.Join(", ", profiles)}");
            }
            catch (Exception exception)
            {
                Log.LogError($"[FAILED] OpenXR controller profiles: {exception.GetBaseException().Message}. " +
                             "Controllers won't work with OpenXR; OpenVR and the rest of SBGVR work as before.");
            }
        }

        /// <summary>
        /// Applies one feature's Harmony patches. A feature whose patch fails is removed again and logged, and
        /// the other features keep working.
        /// </summary>
        private static bool Patch(string feature, Type patchClass)
        {
            try
            {
                Harmony.CreateClassProcessor(patchClass).Patch();
                Log.LogInfo($"[ok] {feature}");
                return true;
            }
            catch (Exception exception)
            {
                Log.LogError($"[FAILED] {feature}: {exception.GetBaseException().Message}. This feature is off; the rest of SBGVR works as before.");
                try
                {
                    UnpatchClass(patchClass);
                }
                catch (Exception unpatchException)
                {
                    Log.LogWarning($"Couldn't fully remove the patches for {feature}: {unpatchException.Message}");
                }

                return false;
            }
        }

        /// <summary>Logs a feature that wasn't started because one it builds on failed (see <see cref="Patch"/>).</summary>
        private static void Skipped(string feature, string needs)
        {
            Log.LogWarning($"[skipped] {feature}: needs {needs}, which failed.");
        }

        private static void UnpatchClass(Type patchClass)
        {
            foreach (var original in Harmony.GetPatchedMethods())
            {
                var info = Harmony.GetPatchInfo(original);
                foreach (var patch in info.Prefixes) Remove(original, patch);
                foreach (var patch in info.Postfixes) Remove(original, patch);
                foreach (var patch in info.Transpilers) Remove(original, patch);
            }

            void Remove(System.Reflection.MethodBase original, HarmonyLib.Patch patch)
            {
                if (patch.owner == Guid && patch.PatchMethod.DeclaringType == patchClass)
                    Harmony.Unpatch(original, patch.PatchMethod);
            }
        }

        private static void Add(GameObject host, string feature, Type component)
        {
            try
            {
                host.AddComponent(component);
                Log.LogInfo($"[ok] {feature}");
            }
            catch (Exception exception)
            {
                Log.LogError($"[FAILED] {feature}: {exception.GetBaseException().Message}");
            }
        }
    }
}
