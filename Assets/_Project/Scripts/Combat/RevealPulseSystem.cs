using System;
using UnityEngine;

namespace CosmereHunt.Core
{
    public static class RevealPulseSystem
    {
        // Optional: if you ever want listeners (UI, VFX, debug rings, etc)
        public static event Action<Vector3, float, float> OnRevealPulse;

        // Used by ZincVialPowerup to respawn after the charge is spent
        public static event Action OnRevealConsumed;

        public static void EmitPulse(Vector3 origin, float radius, float durationSeconds)
        {
            OnRevealPulse?.Invoke(origin, radius, durationSeconds);
            Debug.Log($"[RevealPulse] Emit origin={origin} r={radius} dur={durationSeconds}");
        }

        // Canon name (what your ZincVialPowerup expects conceptually)
        public static void NotifyRevealConsumed()
        {
            OnRevealConsumed?.Invoke();
            Debug.Log("[RevealPulse] Consumed -> request vial respawn");
        }

        // Backwards-compat alias (fixes your current compile error)
        public static void NotifyConsumed()
        {
            NotifyRevealConsumed();
        }
    }
}
