// SBGVR: Super Battle Golf fixes for UUVR.
// Copyright (c) 2026 lmkHenlo. Licensed under the GNU GPL v3.0 or later; see LICENSE.

using System;
using System.Collections.Generic;
using UnityEngine;

namespace SBGVR.Controls
{
    /// <summary>Which VR controllers a haptic pulse plays on.</summary>
    internal enum HapticHands
    {
        Both,

        /// <summary>The controller weapons aim with (VR Controls.DominantHand).</summary>
        Aiming,
    }

    /// <summary>
    /// VR Controls.HapticStrength: vibrates the VR controllers for moments in the game (<see cref="HapticSwingPatches"/>
    /// and the other haptic patches), and while you charge a swing or the railgun. The game has no rumble of its own,
    /// so SBGVR chooses the moments.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Pulses go through Unity's XR haptics (<see cref="UnityEngine.XR.InputDevice.SendHapticImpulse"/>), which the
    /// OpenXR plug-in passes to the controller's haptic output. A new impulse replaces the one playing on that
    /// controller, so each controller mixes what's active: it plays the strongest pulse, sends again only when the
    /// strength changes or a longer pulse starts, and when a pulse ends, plays what's left of the others. The charging
    /// rumble is sent as short impulses (<see cref="HoldChunk"/>) renewed before they run out, so it follows the charge
    /// and stops soon after the charge does.
    /// </para>
    /// <para>
    /// Strengths are 0 to 1 at HapticStrength 1, scaled by HapticStrength up to the controller's maximum. Nothing plays
    /// unless VR runs and the controllers are what you're playing with (<see cref="MotionControls.InUse"/>).
    /// </para>
    /// </remarks>
    internal sealed class Haptics : MonoBehaviour
    {
        /// <summary>How long each impulse of the charging rumble lasts; it's renewed before it runs out.</summary>
        private const float HoldChunk = 0.12f;

        /// <summary>The charging rumble is renewed when its impulse has less than this left.</summary>
        private const float HoldRenewMargin = 0.05f;

        /// <summary>A change in strength smaller than this doesn't send a new impulse.</summary>
        private const float StrengthStep = 0.05f;

        private const float MinAmplitude = 0.02f;
        private const float MinSeconds = 0.02f;

        private static Haptics _instance;

        private readonly Channel _left = new Channel(ControllerHand.Left);
        private readonly Channel _right = new Channel(ControllerHand.Right);
        private Channel[] _both;
        private Channel[] _leftOnly;
        private Channel[] _rightOnly;

        private bool _active;
        private bool _chargesFailed;

        private struct Pulse
        {
            public float Strength;
            public float Start;
            public float End;
        }

        /// <summary>One controller: its pulses, its charging rumble, and the impulse last sent to it.</summary>
        private sealed class Channel
        {
            internal readonly ControllerHand Hand;
            internal readonly List<Pulse> Pulses = new List<Pulse>();
            internal float Hold;
            internal float SentAmplitude;
            internal float SentUntil = -1f;

            internal Channel(ControllerHand hand)
            {
                Hand = hand;
            }
        }

        /// <summary>Whether pulses play now: VR runs, the controllers are in use and HapticStrength is above 0.</summary>
        internal static bool Active => _instance != null && _instance._active;

        private void Awake()
        {
            _both = new[] { _left, _right };
            _leftOnly = new[] { _left };
            _rightOnly = new[] { _right };
        }

        private void OnEnable()
        {
            _instance = this;
        }

        private void OnDisable()
        {
            if (_instance == this) _instance = null;
            _active = false;
            Stop();
        }

        /// <summary>
        /// Plays a pulse of <paramref name="strength"/> (0 to 1 at HapticStrength 1) for <paramref name="seconds"/>,
        /// starting after <paramref name="delay"/> seconds. <paramref name="what"/> names it in the diagnostics log.
        /// </summary>
        internal static void Play(HapticHands hands, float strength, float seconds, string what, float delay = 0f)
        {
            var haptics = _instance;
            if (haptics == null || !haptics._active || strength <= 0f || seconds <= 0f) return;

            var now = Time.unscaledTime;
            var pulse = new Pulse
            {
                Strength = strength,
                Start = now + Mathf.Max(delay, 0f),
                End = now + Mathf.Max(delay, 0f) + Mathf.Max(seconds, MinSeconds),
            };
            foreach (var channel in haptics.ChannelsFor(hands))
            {
                channel.Pulses.Add(pulse);
                // Straight away rather than in the next Update, so the pulse lands on the frame of the moment.
                if (delay <= 0f) haptics.Mix(channel, now);
            }

            if (Settings.DiagnosticsEnabled.Value)
            {
                var where = hands == HapticHands.Both ? "both controllers" : $"{Settings.DominantHand.Value} controller";
                var after = delay > 0f ? $", after {delay:0.00} s" : "";
                Plugin.Log.LogInfo($"[diag] Haptics: {what}: {where}, {strength:0.00} for {seconds:0.00} s{after}.");
            }
        }

        private Channel[] ChannelsFor(HapticHands hands)
        {
            if (hands == HapticHands.Both) return _both;
            return Settings.DominantHand.Value == ControllerHand.Left ? _leftOnly : _rightOnly;
        }

        private void Update()
        {
            var active = VrState.IsRunning && MotionControls.InUse && Settings.HapticStrength.Value > 0f;
            if (active != _active)
            {
                _active = active;
                if (!active) Stop();
            }

            if (!active) return;

            float swing = 0f, railgun = 0f;
            if (!_chargesFailed)
            {
                try
                {
                    ReadCharges(out swing, out railgun);
                }
                catch (Exception exception)
                {
                    // Kept apart from the rest: if a game update renamed what this reads, only the charging rumble stops.
                    _chargesFailed = true;
                    Plugin.Log.LogError($"[FAILED] Haptics: charging rumble: {exception.GetBaseException().Message}. The other haptics keep working.");
                }
            }

            var railgunLeft = Settings.DominantHand.Value == ControllerHand.Left;
            _left.Hold = Mathf.Max(swing, railgunLeft ? railgun : 0f);
            _right.Hold = Mathf.Max(swing, railgunLeft ? 0f : railgun);

            var now = Time.unscaledTime;
            Mix(_left, now);
            Mix(_right, now);
        }

        /// <summary>
        /// The charging rumble: on both controllers while you charge a swing, rising with the charge; on the aiming
        /// controller while you charge the railgun or fireball, rising with its charge.
        /// </summary>
        private static void ReadCharges(out float swing, out float aiming)
        {
            swing = 0f;
            aiming = 0f;

            var golfer = GameManager.LocalPlayerAsGolfer;
            if (golfer != null && golfer.IsChargingSwing)
                swing = 0.08f + 0.22f * Mathf.Clamp01(golfer.SwingNormalizedCharge);

            var player = GameManager.LocalPlayerInfo;
            if (player != null && player.NetworkedEquippedItem == ItemType.Railgun)
            {
                var use = player.NetworkedCurrentItemUse;
                if (use == ItemUseType.Charging || use == ItemUseType.FullyCharged)
                    aiming = 0.08f + 0.32f * Mathf.Clamp01(player.NetworkitemNormalizedCharge);
            }

            var inventory = GameManager.LocalPlayerInventory;
            if (inventory != null && GameManager.ItemSettings != null &&
                inventory.GetEffectivelyEquippedItem(false) == ItemType.Fireball)
            {
                var fireballUse = inventory.CurrentItemUse;
                if (fireballUse == ItemUseType.Regular || fireballUse == ItemUseType.Alt)
                {
                    var chargeDuration = fireballUse == ItemUseType.Alt
                        ? GameManager.ItemSettings.FireballAirhornReactionChargeDuration
                        : GameManager.ItemSettings.FireballChargeDuration;
                    var elapsed = BMath.GetTimeSince(inventory.ItemUseTimestamp);
                    if (chargeDuration > 0f && elapsed >= 0f && elapsed < chargeDuration)
                        aiming = Mathf.Max(aiming, 0.08f + 0.27f * Mathf.Clamp01(elapsed / chargeDuration));
                }
            }
        }

        /// <summary>Plays the strongest of the controller's active pulses and its charging rumble, if it isn't already.</summary>
        private void Mix(Channel channel, float now)
        {
            float best = 0f, bestEnd = 0f;
            var pulses = channel.Pulses;
            for (var i = pulses.Count - 1; i >= 0; i--)
            {
                var pulse = pulses[i];
                if (pulse.End <= now)
                {
                    pulses.RemoveAt(i);
                    continue;
                }

                if (pulse.Start > now) continue;
                if (pulse.Strength > best || (pulse.Strength >= best && pulse.End > bestEnd))
                {
                    best = pulse.Strength;
                    bestEnd = pulse.End;
                }
            }

            var holding = channel.Hold > best;
            if (holding)
            {
                best = channel.Hold;
                bestEnd = now + HoldChunk;
            }

            var amplitude = Mathf.Clamp01(best * Settings.HapticStrength.Value);
            // Nothing to play: an impulse still playing runs out by itself.
            if (amplitude < MinAmplitude) return;

            var send = channel.SentUntil <= now
                       || Mathf.Abs(amplitude - channel.SentAmplitude) >= StrengthStep
                       || (holding
                           ? channel.SentUntil - now < HoldRenewMargin
                           : bestEnd > channel.SentUntil + MinSeconds);
            if (!send) return;

            var seconds = Mathf.Max(bestEnd - now, MinSeconds);
            if (MotionControls.TryGetController(channel.Hand, out var device) && device.SendHapticImpulse(0, amplitude, seconds))
            {
                channel.SentAmplitude = amplitude;
                channel.SentUntil = now + seconds;
            }
        }

        /// <summary>Stops both controllers and forgets their pulses.</summary>
        private void Stop()
        {
            if (_both == null) return;
            var now = Time.unscaledTime;
            foreach (var channel in _both)
            {
                channel.Pulses.Clear();
                channel.Hold = 0f;
                if (channel.SentUntil > now && MotionControls.TryGetController(channel.Hand, out var device))
                    device.StopHaptics();
                channel.SentAmplitude = 0f;
                channel.SentUntil = -1f;
            }
        }
    }
}
