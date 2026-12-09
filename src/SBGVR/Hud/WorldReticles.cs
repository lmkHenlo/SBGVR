// SBGVR: Super Battle Golf fixes for UUVR.
// Copyright (c) 2026 lmkHenlo. Licensed under the GNU GPL v3.0 or later; see LICENSE.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SBGVR.Hud
{
    /// <summary>
    /// VR HUD.WorldSpaceReticles: draws the weapon reticles in the world at the point being aimed at, instead
    /// of on UUVR's floating screen 1 m away, where each eye saw them in a different place against a target
    /// tens of metres off (a cross-eyed reticle).
    ///
    /// Items aim straight out from the game camera, and their reticles sit at the centre of the game's
    /// screen, so only the reticle's distance changes. A gun's crosshair (dueling pistol, elephant gun, rocket
    /// launcher, railgun) goes at the game's own aim point for the shot (<see cref="GameAimPoint"/>), up to the
    /// gun's range. Every other reticle, or a gun's if that isn't available, goes where a ray from the camera
    /// along its forward, past the local player's own character, hits, or at <see cref="SkyDistance"/> if it
    /// hits nothing. The distance glides to a new value rather than jumping,
    /// so the eyes can follow when the aim sweeps from something near to something far. The reticle keeps its
    /// size on the floating screen and is drawn like a world-space marker (<see cref="WorldMarker"/>).
    /// </summary>
    [DefaultExecutionOrder(30000)]
    internal sealed class WorldReticles : MonoBehaviour
    {
        private const float SkyDistance = 50f;
        private const float MinimumDistance = 2f;
        private const float MaximumDistance = 150f;
        private const float MaximumRayDistance = 500f;

        /// <summary>Roughly how long the reticle takes to reach a new distance, in seconds.</summary>
        private const float GlideSeconds = 0.12f;

        private static readonly AccessTools.FieldRef<ReticleManager, GameObject> DisallowedReticle =
            AccessTools.FieldRefAccess<ReticleManager, GameObject>("disallowedReticle");

        private static readonly string[] ReticleFields =
        {
            "duelingPistolReticle", "elephantGunReticle", "rocketLauncherReticle", "freezeBombReticle",
            "flashCameraReticle", "thunderstormReticle", "railgunNonZoomReticle", "railgunZoomReticle",
            "fireballReticle", "switcherooReticle", "wallReticle",
        };

        private static readonly AccessTools.FieldRef<ReticleManager, Reticle>[] Reticles = CreateReticleRefs();

        /// <summary>
        /// Whether a weapon reticle that gets an aim line (see <see cref="DrawsAimLine"/>; never the "can't use here" one) is
        /// drawn in the world this frame, and where.
        /// Read by <see cref="AimLine"/>.
        /// </summary>
        internal static bool AimShowing { get; private set; }

        internal static Vector3 AimPoint { get; private set; }

        private readonly RaycastHit[] _hits = new RaycastHit[32];
        private readonly List<Component> _reticles = new List<Component>();
        /// <summary>For each entry in <see cref="_reticles"/>: whether <see cref="AimLine"/> draws a line to it.</summary>
        private readonly List<bool> _drawsAimLine = new List<bool>();
        /// <summary>For each entry in <see cref="_reticles"/>: whether it's a gun's crosshair.</summary>
        private readonly List<bool> _isGun = new List<bool>();
        /// <summary>For each entry in <see cref="_reticles"/>: whether it's the wall placement reticle.</summary>
        private readonly List<bool> _isWall = new List<bool>();
        private static bool _wallAimUnavailable;
        internal static bool WallAimPatchApplied;
        private static Vector3 _cachedWallAimPoint;
        private static int _cachedWallAimFrame = -1;
        private float _logDistance;
        private bool _wasShowing;

        /// <summary>The gun crosshairs, placed at the game's own aim point (<see cref="GameAimPoint"/>).</summary>
        private static bool IsGun(string reticleField) =>
            reticleField == "duelingPistolReticle" || reticleField == "elephantGunReticle" ||
            reticleField == "rocketLauncherReticle" || reticleField.StartsWith("railgun") ||
            reticleField == "fireballReticle" || reticleField == "switcherooReticle";

        /// <summary>
        /// Whether the aim line draws to this reticle: the dueling pistol, elephant gun, rocket launcher, freeze bomb,
        /// fireball and switcheroo, but not the railgun, thunderstorm, wall or flash camera.
        /// </summary>
        private static bool DrawsAimLine(string reticleField) =>
            !reticleField.StartsWith("railgun") && reticleField != "thunderstormReticle" &&
            reticleField != "wallReticle" && reticleField != "flashCameraReticle";

        private static AccessTools.FieldRef<ReticleManager, Reticle>[] CreateReticleRefs()
        {
            var refs = new AccessTools.FieldRef<ReticleManager, Reticle>[ReticleFields.Length];
            for (var i = 0; i < refs.Length; i++) refs[i] = AccessTools.FieldRefAccess<ReticleManager, Reticle>(ReticleFields[i]);
            return refs;
        }

        private void Awake() => AfterGameLayout.Reticles = this;

        private void OnDestroy()
        {
            if (AfterGameLayout.Reticles == this) AfterGameLayout.Reticles = null;
        }

        // Only if AfterGameLayout couldn't register; it normally places the reticles later in the frame.
        private void LateUpdate()
        {
            if (!AfterGameLayout.Registered) Place();
        }

        /// <summary>Places the weapon reticles for this frame.</summary>
        internal void Place()
        {
            _reticles.Clear();
            _drawsAimLine.Clear();
            _isGun.Clear();
            _isWall.Clear();
            if (SingletonBehaviour<ReticleManager>.HasInstance)
            {
                var manager = SingletonBehaviour<ReticleManager>.Instance;
                for (var i = 0; i < Reticles.Length; i++)
                {
                    var component = Reticles[i](manager);
                    if (component == null) continue;
                    _reticles.Add(component);
                    _drawsAimLine.Add(DrawsAimLine(ReticleFields[i]));
                    _isGun.Add(IsGun(ReticleFields[i]));
                    _isWall.Add(ReticleFields[i] == "wallReticle");
                }

                var disallowed = DisallowedReticle(manager);
                if (disallowed != null)
                {
                    _reticles.Add(disallowed.transform);
                    _drawsAimLine.Add(false);
                    _isGun.Add(false);
                    _isWall.Add(false);
                }
            }

            var enabled = WorldMarker.Enabled && Settings.WorldSpaceReticles.Value;
            var camera = enabled ? VrState.ViewCamera() : null;
            var showing = false;
            var weaponShowing = false;
            var gunShowing = false;
            var wallShowing = false;
            for (var i = 0; i < _reticles.Count; i++)
            {
                if (camera == null || !_reticles[i].gameObject.activeSelf) continue;
                showing = true;
                if (_drawsAimLine[i]) weaponShowing = true;
                if (_isGun[i]) gunShowing = true;
                if (_isWall[i]) wallShowing = true;
            }

            var point = Vector3.zero;
            if (showing)
            {
                // Weapons aim along the camera, along the controller with VR Controls.ControllerAiming, or along
                // your head in first person.
                if (!Controls.ControllerAim.TryGetWeaponRay(out var origin, out var direction))
                {
                    origin = camera.transform.position;
                    direction = camera.transform.forward;
                }
                direction.Normalize();

                // A gun's crosshair: where the game will send the shot. It lies on this ray (the game casts the
                // same one), so only its distance is taken, up to the gun's range rather than MaximumDistance.
                // The wall reticle uses the game's own wall placement aim point so it matches the wall preview.
                float distance;
                if (gunShowing && GameAimPoint.TryGet(out var gunPoint, out var range))
                    distance = Mathf.Clamp(Vector3.Distance(origin, gunPoint), MinimumDistance, Mathf.Max(MinimumDistance, range));
                else if (wallShowing && TryGetWallAimPoint(out var wallPoint))
                    distance = Mathf.Clamp(Vector3.Distance(origin, wallPoint), MinimumDistance, MaximumDistance);
                else
                    distance = AimDistance(origin, direction);
                var target = Mathf.Log(distance);
                _logDistance = _wasShowing
                    ? Mathf.Lerp(_logDistance, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime / GlideSeconds))
                    : target;
                point = origin + direction * Mathf.Exp(_logDistance);
            }

            _wasShowing = showing;
            foreach (var reticle in _reticles)
                WorldMarker.Place(reticle, point, showing && reticle.gameObject.activeSelf, reticle: true);

            AimShowing = weaponShowing;
            AimPoint = point;
            if (!weaponShowing) return;

            // The line goes to the crosshair's middle as drawn. Some reticles (the freeze bomb's) aren't drawn
            // centred on their own origin, which is what sits on the aim point.
            for (var i = 0; i < _reticles.Count; i++)
            {
                if (!_drawsAimLine[i] || !_reticles[i].gameObject.activeSelf) continue;
                if (TryGetDrawnCentre(_reticles[i].transform, out var centre)) AimPoint = centre;
                LogCentreOffset(_reticles[i], point);
                break;
            }
        }

        private static readonly List<Graphic> Graphics = new List<Graphic>();
        private static readonly Vector3[] Corners = new Vector3[4];
        private readonly HashSet<Component> _loggedCentres = new HashSet<Component>();

        /// <summary>The middle of everything the reticle draws, in world space.</summary>
        private static bool TryGetDrawnCentre(Transform reticle, out Vector3 centre)
        {
            centre = default;
            var bounds = new Bounds();
            var any = false;
            reticle.GetComponentsInChildren(false, Graphics);
            foreach (var graphic in Graphics)
            {
                if (!graphic.enabled || graphic.color.a <= 0f) continue;
                graphic.rectTransform.GetWorldCorners(Corners);
                foreach (var corner in Corners)
                {
                    if (!any) bounds = new Bounds(corner, Vector3.zero);
                    else bounds.Encapsulate(corner);
                    any = true;
                }
            }

            Graphics.Clear();
            if (any) centre = bounds.center;
            return any;
        }

        /// <summary>Logs once per reticle how far its drawn middle sits from its origin, for bug reports.</summary>
        private void LogCentreOffset(Component reticle, Vector3 origin)
        {
            if (!Settings.DiagnosticsEnabled.Value || !_loggedCentres.Add(reticle)) return;
            var scale = reticle.transform.lossyScale.y;
            var offset = scale > 0f ? reticle.transform.InverseTransformVector(AimPoint - origin) : Vector3.zero;
            Plugin.Log.LogInfo($"[diag] Aim line: '{reticle.name}' is drawn centred {offset.x:0.#}, {offset.y:0.#} " +
                               "HUD units from its origin; the line ends at the drawn centre.");
        }

        internal static void RecordWallAimPoint(Vector3 point)
        {
            _cachedWallAimPoint = point;
            _cachedWallAimFrame = Time.frameCount;
        }

        /// <summary>The game's own wall placement point, or false if unavailable.</summary>
        private static bool TryGetWallAimPoint(out Vector3 point)
        {
            if (WallAimPatchApplied)
            {
                if (Time.frameCount - _cachedWallAimFrame <= 1)
                {
                    point = _cachedWallAimPoint;
                    return true;
                }

                point = default;
                return false;
            }

            point = default;
            if (_wallAimUnavailable) return false;

            try
            {
                return TryGetWallAimPointFromGame(out point);
            }
            catch (Exception exception) when (exception is MissingMemberException || exception is TypeLoadException)
            {
                _wallAimUnavailable = true;
                Plugin.Log.LogError($"Wall reticle: the game's wall aiming code has changed ({exception.GetBaseException().Message}). " +
                                    "Wall reticle uses SBGVR's own raycast instead.");
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool TryGetWallAimPointFromGame(out Vector3 point)
        {
            point = default;
            var inventory = GameManager.LocalPlayerInventory;
            return inventory != null && inventory.TryGetWallAimPoint(out point, out _);
        }

        /// <summary>How far along the aim it meets something solid, past the local player.</summary>
        private float AimDistance(Vector3 origin, Vector3 direction)
        {
            var count = Physics.RaycastNonAlloc(origin, direction, _hits, MaximumRayDistance,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            var localPlayer = GameManager.LocalPlayerInfo;
            var nearest = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                var hit = _hits[i];
                if (hit.distance >= nearest || hit.collider == null) continue;
                if (localPlayer != null && hit.collider.transform.IsChildOf(localPlayer.transform)) continue;
                nearest = hit.distance;
            }

            var distance = nearest < float.MaxValue ? nearest : SkyDistance;
            return Mathf.Clamp(distance, MinimumDistance, MaximumDistance);
        }
    }

    /// <summary>Caches the game's own wall placement point each frame so <see cref="WorldReticles"/> doesn't re-raycast it.</summary>
    [HarmonyPatch]
    internal static class WallAimPointPatches
    {
        [HarmonyPatch(typeof(PlayerInventory), nameof(PlayerInventory.TryGetWallAimPoint))]
        [HarmonyPostfix]
        private static void AfterTryGetWallAimPoint(PlayerInventory __instance, bool __result, Vector3 aimPoint)
        {
            if (__result && __instance.isLocalPlayer) WorldReticles.RecordWallAimPoint(aimPoint);
        }
    }
}
