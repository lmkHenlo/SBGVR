// SBGVR: Super Battle Golf fixes for UUVR.
// Copyright (c) 2026 lmkHenlo. Licensed under the GNU GPL v3.0 or later; see LICENSE.

using System;
using System.Diagnostics;
using HarmonyLib;
using UnityEngine;

namespace SBGVR.Controls
{
    // The moments the VR controllers vibrate for (Haptics), in groups that are patched apart, so a game update that
    // breaks one group leaves the others working. Most hooks are on PlayerAudio: the game plays a sound for nearly
    // everything your character does, and its ...ForAllClients methods run only for your own character's actions,
    // on your PC. The ...LocalOnly ones and the state changes also run for other players, so every hook checks that
    // it's your own character. A hook never lets an error reach the game: it's logged once and that hook stops.

    /// <summary>Haptics: swing hits. Both controllers, stronger with the swing's power and a little more overcharged.</summary>
    [HarmonyPatch]
    internal static class HapticSwingPatches
    {
        private static float _power;

        /// <summary>The swing starts: remember its power for the hit (the game sends the swing before its hits).</summary>
        [HarmonyPatch(typeof(PlayerAudio), "PlaySwingForAllClients")]
        [HarmonyPostfix]
        private static void Swung(PlayerAudio __instance, float __0)
        {
            try
            {
                if (__instance.isLocalPlayer) _power = __0;
            }
            catch (Exception exception)
            {
                HapticFailures.Report("swing", exception);
            }
        }

        /// <summary>The club connects with a ball, a player or an item.</summary>
        [HarmonyPatch(typeof(PlayerAudio), "PlaySwingHitForAllClients")]
        [HarmonyPostfix]
        private static void Hit(PlayerAudio __instance, object __0, object __1)
        {
            try
            {
                if (__0 == null || !__instance.isLocalPlayer) return;
                var power = Mathf.Clamp01(_power);
                var overcharged = _power > 1f;
                Haptics.Play(HapticHands.Both,
                    0.45f + 0.45f * power + (overcharged ? 0.1f : 0f),
                    0.06f + 0.1f * power + (overcharged ? 0.06f : 0f),
                    $"swing hit ({__1}, power {_power:0.00})");
            }
            catch (Exception exception)
            {
                HapticFailures.Report("swing hit", exception);
            }
        }
    }

    /// <summary>Haptics: gun shots, on the controller that aims (VR Controls.DominantHand).</summary>
    [HarmonyPatch]
    internal static class HapticWeaponPatches
    {
        [HarmonyPatch(typeof(PlayerAudio), "PlayPistolShotForAllClients")]
        [HarmonyPostfix]
        private static void Pistol(PlayerAudio __instance) => Shot(__instance, 0.7f, 0.08f, "dueling pistol shot");

        [HarmonyPatch(typeof(PlayerAudio), "PlayElephantGunShotForAllClients")]
        [HarmonyPostfix]
        private static void ElephantGun(PlayerAudio __instance) => Shot(__instance, 1f, 0.18f, "elephant gun shot");

        [HarmonyPatch(typeof(PlayerAudio), "PlayRailgunShotForAllClients")]
        [HarmonyPostfix]
        private static void Railgun(PlayerAudio __instance) => Shot(__instance, 1f, 0.25f, "railgun shot");

        [HarmonyPatch(typeof(PlayerAudio), "PlayRocketLauncherShotForAllClients")]
        [HarmonyPostfix]
        private static void RocketLauncher(PlayerAudio __instance) => Shot(__instance, 0.9f, 0.22f, "rocket launcher shot");

        [HarmonyPatch(typeof(PlayerAudio), "PlayFreezeBombShotForAllClients")]
        [HarmonyPostfix]
        private static void FreezeBomb(PlayerAudio __instance) => Shot(__instance, 0.6f, 0.12f, "freeze bomb shot");

        [HarmonyPatch(typeof(PlayerAudio), "PlayFireballLaunchForAllClients")]
        [HarmonyPostfix]
        private static void Fireball(PlayerAudio __instance) => Shot(__instance, 0.85f, 0.18f, "fireball launch");

        [HarmonyPatch(typeof(PlayerInventory), "OnShotSwitcheroo")]
        [HarmonyPostfix]
        private static void Switcheroo(PlayerInventory __instance)
        {
            try
            {
                if (__instance.isLocalPlayer) Haptics.Play(HapticHands.Aiming, 0.7f, 0.12f, "switcheroo shot");
            }
            catch (Exception exception)
            {
                HapticFailures.Report("switcheroo shot", exception);
            }
        }

        private static void Shot(PlayerAudio audio, float strength, float seconds, string what)
        {
            try
            {
                if (audio.isLocalPlayer) Haptics.Play(HapticHands.Aiming, strength, seconds, what);
            }
            catch (Exception exception)
            {
                HapticFailures.Report(what, exception);
            }
        }
    }

    /// <summary>Haptics: being knocked out, on both controllers.</summary>
    [HarmonyPatch]
    internal static class HapticKnockoutPatches
    {
        [HarmonyPatch(typeof(PlayerGolfer), "InformLocalPlayerKnockedOut")]
        [HarmonyPostfix]
        private static void KnockedOut(PlayerGolfer __instance, object __2)
        {
            try
            {
                if (__instance.isLocalPlayer) Haptics.Play(HapticHands.Both, 0.9f, 0.35f, $"knocked out ({__2})");
            }
            catch (Exception exception)
            {
                HapticFailures.Report("knockout", exception);
            }
        }
    }

    /// <summary>
    /// Haptics: explosions and other big impacts near you, on both controllers. They follow the game's camera shake
    /// (<c>CameraModuleController.Shake</c>), fading with distance by the shake's own curve, but not the Screen shake
    /// settings, so they're felt with screen shake off too. What shook the camera decides the feel: explosions and
    /// lightning strongest, a giant's landing less, a giant's footsteps lightly. Shakes from your own items (the rocket
    /// launcher's and freeze bomb's recoil, planting a landmine, railgun shots) are left out: the shot has its own pulse.
    /// </summary>
    [HarmonyPatch]
    internal static class HapticExplosionPatches
    {
        [HarmonyPatch(typeof(CameraModuleController), "Shake", new[] { typeof(ScreenshakeSettings), typeof(float), typeof(float) })]
        [HarmonyPostfix]
        private static void Shake(ScreenshakeSettings __0, float __1) => Felt(__0, null, __1);

        [HarmonyPatch(typeof(CameraModuleController), "Shake", new[] { typeof(ScreenshakeSettings), typeof(Vector3), typeof(float), typeof(float) })]
        [HarmonyPostfix]
        private static void ShakeFrom(ScreenshakeSettings __0, Vector3 __1, float __2) => Felt(__0, __1, __2);

        private static void Felt(ScreenshakeSettings settings, Vector3? source, float intensityFactor)
        {
            try
            {
                // Before anything else: the stack walk below isn't free, and most of the time nothing would play.
                if (!Haptics.Active || settings == null) return;

                var cam = GameManager.CameraGameplaySettings;
                string cause = null;
                bool isFootstep = false, isLanding = false;
                if (cam != null)
                {
                    if (ReferenceEquals(settings, cam.RocketLaunchScreenshakeSettings) ||
                        ReferenceEquals(settings, cam.FreezeBombShotScreenshakeSettings) ||
                        ReferenceEquals(settings, cam.LandminePlantJamScreenshakeSettings) ||
                        ReferenceEquals(settings, cam.LandminePlantStompScreenshakeSettings) ||
                        ReferenceEquals(settings, cam.FireballChargeUpScreenshakeSettings) ||
                        ReferenceEquals(settings, cam.FireballLaunchScreenshakeSettings))
                        return;

                    if (ReferenceEquals(settings, cam.JumboBurgerGiantFormFootstepScreenshakeSettings))
                    {
                        isFootstep = true;
                        cause = "giant footstep";
                    }
                    else if (ReferenceEquals(settings, cam.JumboBurgerGiantFormLandingScreenshakeSettings))
                    {
                        isLanding = true;
                        cause = "giant landing";
                    }
                }

                if (cause == null)
                {
                    cause = Cause();
                    if (cause.StartsWith("PlayerInventory.", StringComparison.Ordinal)) return;
                    isFootstep = cause.StartsWith("PlayerMovement.", StringComparison.Ordinal) && cause.Contains("Footstep");
                    isLanding = cause.StartsWith("PlayerMovement.", StringComparison.Ordinal) && cause.Contains("Landing");
                }

                var falloff = 1f;
                if (source.HasValue)
                {
                    var camera = GameManager.Camera;
                    if (camera == null) return;
                    var distance = Vector3.Distance(source.Value, camera.transform.position);
                    falloff = Mathf.Clamp01(settings.DistanceIntensityFactor.Evaluate(distance));
                }

                var factor = falloff * Mathf.Clamp(intensityFactor, 0f, 1.5f);
                float strength, seconds;
                if (isFootstep)
                {
                    strength = 0.3f * factor;
                    seconds = 0.06f;
                }
                else if (isLanding)
                {
                    strength = 0.8f * factor;
                    seconds = 0.2f;
                }
                else
                {
                    strength = Mathf.Min(factor, 1f);
                    seconds = 0.12f + 0.23f * Mathf.Clamp01(factor);
                }

                if (strength < 0.05f) return;
                Haptics.Play(HapticHands.Both, strength, seconds, $"camera shake from {cause} (falloff {falloff:0.00})");
            }
            catch (Exception exception)
            {
                HapticFailures.Report("camera shake", exception);
            }
        }

        /// <summary>
        /// What called <c>Shake</c>, as "Class.Method", or for a coroutine or local function, "Class.&lt;Name&gt;...".
        /// Harmony's and SBGVR's own frames are skipped.
        /// </summary>
        private static string Cause()
        {
            var frames = new StackTrace(1, false).GetFrames();
            if (frames == null) return "";
            foreach (var frame in frames)
            {
                var method = frame.GetMethod();
                var type = method?.DeclaringType;
                if (type == null || type.Assembly.IsDynamic || type == typeof(CameraModuleController) ||
                    type.Assembly == typeof(HapticExplosionPatches).Assembly)
                    continue;

                var fullName = type.FullName ?? "";
                if (fullName.StartsWith("HarmonyLib", StringComparison.Ordinal) ||
                    fullName.StartsWith("MonoMod", StringComparison.Ordinal) ||
                    fullName.StartsWith("DMD", StringComparison.Ordinal))
                    continue;

                var outer = type;
                while (outer.DeclaringType != null) outer = outer.DeclaringType;
                return outer.Name + "." + (outer != type ? type.Name : method.Name);
            }

            return "";
        }
    }

    /// <summary>
    /// Haptics: smaller moments, lightly on both controllers: using an item (airhorn, coffee, flash camera), planting a
    /// landmine, calling the orbital laser, the electromagnet shield turning on, spring boots, being frozen or chilled,
    /// and a double pulse for sinking a putt.
    /// </summary>
    [HarmonyPatch]
    internal static class HapticMomentPatches
    {
        [HarmonyPatch(typeof(PlayerAudio), "PlayItemUseForAllClients")]
        [HarmonyPostfix]
        private static void ItemUsed(PlayerAudio __instance, object __0) => Light(__instance, 0.35f, 0.06f, $"item use ({__0})");

        [HarmonyPatch(typeof(PlayerAudio), "PlayLandminePlantForAllClients")]
        [HarmonyPostfix]
        private static void LandminePlanted(PlayerAudio __instance) => Light(__instance, 0.4f, 0.08f, "landmine planted");

        [HarmonyPatch(typeof(PlayerInventory), "PlayWallStaffPlacedEffectsInternal")]
        [HarmonyPostfix]
        private static void WallPlaced(PlayerInventory __instance)
        {
            try
            {
                if (__instance.isLocalPlayer) Haptics.Play(HapticHands.Both, 0.45f, 0.1f, "wall placed");
            }
            catch (Exception exception)
            {
                HapticFailures.Report("wall placed", exception);
            }
        }

        [HarmonyPatch(typeof(PlayerAudio), "PlayOrbitalLaserActivationLocalOnly")]
        [HarmonyPostfix]
        private static void OrbitalLaser(PlayerAudio __instance) => Light(__instance, 0.5f, 0.12f, "orbital laser called");

        [HarmonyPatch(typeof(PlayerAudio), "PlaySpringBootsActivationLocalOnly")]
        [HarmonyPostfix]
        private static void SpringBoots(PlayerAudio __instance) => Light(__instance, 0.5f, 0.1f, "spring boots");

        [HarmonyPatch(typeof(PlayerAudio), "SetElectromagnetShieldActiveLocalOnly")]
        [HarmonyPostfix]
        private static void Electromagnet(PlayerAudio __instance, bool __0)
        {
            if (__0) Light(__instance, 0.45f, 0.1f, "electromagnet shield on");
        }

        [HarmonyPatch(typeof(PlayerAudio), "InformPlayerFrozen")]
        [HarmonyPostfix]
        private static void Frozen(PlayerAudio __instance, object __0)
        {
            var state = __0?.ToString();
            if (state == "Frozen") Light(__instance, 0.6f, 0.25f, "frozen");
            else if (state == "Chilled") Light(__instance, 0.3f, 0.1f, "chilled");
        }

        [HarmonyPatch(typeof(PlayerGolfer), "InformScored")]
        [HarmonyPostfix]
        private static void Scored(PlayerGolfer __instance)
        {
            try
            {
                if (!__instance.isLocalPlayer) return;
                Haptics.Play(HapticHands.Both, 0.6f, 0.08f, "sank the putt (1 of 2)");
                Haptics.Play(HapticHands.Both, 0.8f, 0.12f, "sank the putt (2 of 2)", 0.16f);
            }
            catch (Exception exception)
            {
                HapticFailures.Report("sinking a putt", exception);
            }
        }

        private static void Light(PlayerAudio audio, float strength, float seconds, string what)
        {
            try
            {
                if (audio.isLocalPlayer) Haptics.Play(HapticHands.Both, strength, seconds, what);
            }
            catch (Exception exception)
            {
                HapticFailures.Report(what, exception);
            }
        }
    }

    /// <summary>Logs a haptic hook's error once, so it can't flood the log or reach the game.</summary>
    internal static class HapticFailures
    {
        private static readonly System.Collections.Generic.HashSet<string> Reported = new System.Collections.Generic.HashSet<string>();

        internal static void Report(string what, Exception exception)
        {
            if (Reported.Add(what))
                Plugin.Log.LogError($"[FAILED] Haptics: {what}: {exception.GetBaseException().Message}. The other haptics keep working.");
        }
    }
}
