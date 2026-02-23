using System.Collections;
using UnityEngine;
using CosmereHunt.Core;

namespace CosmereHunt.Combat
{
    public class ZincVialPowerup : MonoBehaviour
    {
        [Header("Spawn Timing")]
        public float intervalSeconds = 96f;

        // Keep this field if you want it in inspector, but it will no longer be used.
        [Tooltip("Deprecated: Zinc respawn is pickup-driven, not usage-driven.")]
        public float respawnAfterConsumeSeconds = 1f;

        [Header("Runtime")]
        public bool available;
        public bool debugLogs = true;

        [Header("Pickup")]
        public float spinSpeed = 90f;

        private Coroutine spawnRoutine;
        private bool started;

        private Collider cachedCollider;
        private Renderer[] cachedRenderers;

        private void Awake()
        {
            cachedCollider = GetComponent<Collider>();
            cachedRenderers = GetComponentsInChildren<Renderer>(true);
        }

        private void OnEnable()
        {
            InquisitorEntryController.OnHuntersReleased -= HandleHuntersReleased;
            InquisitorEntryController.OnHuntersReleased += HandleHuntersReleased;

            // Start hidden until the first scheduled spawn
            SetVisible(false);
            available = false;
            started = false;
        }

        private void OnDisable()
        {
            InquisitorEntryController.OnHuntersReleased -= HandleHuntersReleased;

            if (spawnRoutine != null)
            {
                StopCoroutine(spawnRoutine);
                spawnRoutine = null;
            }
        }

        private void Update()
        {
            // Spin only when visible/available (optional)
            if (available)
                transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }

        private void HandleHuntersReleased()
        {
            if (started) return;
            started = true;

            ApplyConfigInterval();

            if (debugLogs) Debug.Log("[ZincVialPowerup] Hunters released -> starting first spawn timer.");
            StartSpawnTimer();
        }

        private void StartSpawnTimer()
        {
            // Ensure vial is not currently available while waiting
            SetVisible(false);
            available = false;

            if (spawnRoutine != null)
                StopCoroutine(spawnRoutine);

            spawnRoutine = StartCoroutine(SpawnAfterDelay(intervalSeconds));
        }

        private IEnumerator SpawnAfterDelay(float seconds)
        {
            // Use scaled time (match freezes on end). If you'd rather continue during pause,
            // swap to WaitForSecondsRealtime.
            yield return new WaitForSeconds(seconds);

            SetVisible(true);
            available = true;

            if (debugLogs) Debug.Log("[ZincVialPowerup] Spawned (available=true).");
            spawnRoutine = null;
        }

        private void SetVisible(bool on)
        {
            if (cachedCollider != null) cachedCollider.enabled = on;

            if (cachedRenderers != null)
            {
                for (int i = 0; i < cachedRenderers.Length; i++)
                    if (cachedRenderers[i] != null) cachedRenderers[i].enabled = on;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!available) return;

            // Only Hunters should be able to pick up Zinc.
            // Tag-based gate is fine here because you already apply "Inquisitor" tag on spawn.
            if (!other.CompareTag("Inquisitor"))
                return;

            if (!TryGrantCharge(other))
                return; // If hunter already has charge etc.

            // Pickup-driven respawn cycle:
            if (debugLogs) Debug.Log("[ZincVialPowerup] Picked up -> despawn + restart timer.");
            StartSpawnTimer();
        }

        private void ApplyConfigInterval()
        {
            var sm = ScenarioManager.Instance;
            if (sm != null && sm.CurrentMatchConfig != null)
            {
                intervalSeconds = Mathf.Max(0.1f, sm.CurrentMatchConfig.tinRespawnSeconds);

                if (debugLogs)
                    Debug.Log($"[ZincVialPowerup] Using MatchConfig tinRespawnSeconds={intervalSeconds}");
            }
            else
            {
                if (debugLogs)
                    Debug.LogWarning("[ZincVialPowerup] No MatchConfig found; using inspector intervalSeconds.");
            }
        }

        private bool TryGrantCharge(Collider other)
        {
            var reveal = other.GetComponentInParent<InquisitorRevealController>();
            if (reveal == null) return false;

            // Your controller already handles "only one charge" logic
            return reveal.TryGiveCharge();
        }

    }
}
