// SBGVR: Super Battle Golf fixes for UUVR.
// Copyright (c) 2026 lmkHenlo. Licensed under the GNU GPL v3.0 or later; see LICENSE.

using Coffee.UIExtensions;
using HarmonyLib;
using UnityEngine;

namespace SBGVR.Hud
{
    /// <summary>
    /// Keeps Coffee.UIParticle's hidden 2D mesh-baking camera non-stereo in VR. Without this, Unity defaults the
    /// generated baking camera to <see cref="StereoTargetEyeMask.Both"/>, so while XR is active
    /// <c>ParticleSystemRenderer.BakeMesh</c> bakes UI particles (such as the Match Setup new-course badge ring)
    /// using the stereo headset orientation and skews them into diagonal lines.
    /// </summary>
    [HarmonyPatch]
    internal static class UiParticlePatches
    {
        private const string BakingCameraName = "[generated] UIParticle BakingCamera";

        [HarmonyPatch(typeof(UIParticle), "GetBakeCamera")]
        [HarmonyPostfix]
        private static void KeepBakeCameraNonStereo(Camera __result)
        {
            if (__result != null &&
                __result.stereoTargetEye != StereoTargetEyeMask.None &&
                __result.orthographic &&
                __result.name == BakingCameraName)
            {
                __result.stereoTargetEye = StereoTargetEyeMask.None;
            }
        }
    }
}
