using System.Collections;
using UnityEngine;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Core
{
    /// Minimal life component for Kandra.
    /// Robust against script execution order: retries registration until KandraLifeManager exists.
    public class KandraHealth : MonoBehaviour
    {
        [Header("Runtime")]
        public bool isDead;

        [Header("Potency Runtime")]
        public int knifeHitsRemaining = 1;

        private bool isRegistered;
        private Coroutine registerRoutine;

        [Header("Dev")]
        public bool forceTreatAsKandra = false;
        public bool devAllowPotencyTest = true;
        public KeyCode devPotencyKey = KeyCode.L;
        public float devPotencySeconds = 3.2f;
        public float devPotencySpeedMult = 2f;

        private bool potencyInitialized;

        public bool IsActiveKandra => (forceTreatAsKandra ||
            (ScenarioManager.Instance != null &&
            ScenarioManager.Instance.SelectedLocalRole != null &&
            ScenarioManager.Instance.SelectedLocalRole.teamType == TeamType.Hunted));

        private Coroutine speedBoostRoutine;
        private float baseMoveSpeed = -1f;

        private void OnEnable()
        {
            isDead = false;

            potencyInitialized = false;
            knifeHitsRemaining = 1;

            if (registerRoutine != null) StopCoroutine(registerRoutine);
            registerRoutine = StartCoroutine(RegisterWhenReady());
        }

        private void OnDisable()
        {
            // If the object disappears unexpectedly (scene unload etc), unregister once.
            if (isRegistered && KandraLifeManager.Instance != null)
            {
                KandraLifeManager.Instance.Unregister(this);
                isRegistered = false;
            }

            if (registerRoutine != null)
            {
                StopCoroutine(registerRoutine);
                registerRoutine = null;
            }
        }

        private void Update()
        {
            // DEV TEST ONLY
            if (!isDead && IsActiveKandra && UnityInput.GetKeyDown(KeyCode.K))
            {
                Die();
            }

            // DEV: simulate Potency escape burst (solo testing)
            if (!isDead && devAllowPotencyTest && UnityInput.GetKeyDown(devPotencyKey))
            {
                ApplySpeedBoost(devPotencySeconds, devPotencySpeedMult);
                Debug.Log("[KandraHealth] Dev Potency escape triggered");
            }
        }

        private bool IsKandraRole()
        {
            if (forceTreatAsKandra) return true;

            var sm = ScenarioManager.Instance;
            return sm != null &&
                   sm.SelectedLocalRole != null &&
                   sm.SelectedLocalRole.teamType == TeamType.Hunted;
        }

        private IEnumerator RegisterWhenReady()
        {
            // Only Kandras register
            if (!IsActiveKandra)
                yield break;

            const float timeoutSeconds = 2f;
            float t = 0f;

            while (KandraLifeManager.Instance == null && t < timeoutSeconds)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            if (KandraLifeManager.Instance == null)
            {
                Debug.LogError("[KandraHealth] KandraLifeManager.Instance still null after waiting. Ensure it exists in the scene.");
                yield break;
            }

            KandraLifeManager.Instance.Register(this);
            isRegistered = true;
        }

        private int GetKnifeHitsToDie()
        {
            // Default = 1
            int hits = 1;

            // Blessing-based override (Potency)
            var mods = GetComponent<CosmereHunt.Blessings.IKandraModifiers>();
            if (mods != null)
                hits = Mathf.Max(1, mods.KnifeHitsToDie);

            return hits;
        }

        public void TakeKnifeHit()
        {
            if (isDead) return;

            if (!potencyInitialized)
            {
                knifeHitsRemaining = GetKnifeHitsToDie();
                potencyInitialized = true;
                Debug.Log($"[KandraHealth] Potency init. HitsToDie={knifeHitsRemaining}");
            }

            knifeHitsRemaining--;

            Debug.Log($"[KandraHealth] Took knife hit. Remaining={knifeHitsRemaining}");

            if (knifeHitsRemaining <= 0)
                Die();
        }


        public void ApplySpeedBoost(float seconds, float multiplier)
        {
            var mover = GetComponent<TestFirstPersonController>();
            if (mover == null) return;

            if (baseMoveSpeed < 0f)
                baseMoveSpeed = mover.moveSpeed;

            if (speedBoostRoutine != null)
                StopCoroutine(speedBoostRoutine);

            speedBoostRoutine = StartCoroutine(SpeedBoostRoutine(mover, seconds, multiplier));
        }

        private IEnumerator SpeedBoostRoutine(TestFirstPersonController mover, float seconds, float multiplier)
        {
            mover.moveSpeed = baseMoveSpeed * multiplier;

            yield return new WaitForSeconds(seconds);

            if (mover != null)
                mover.moveSpeed = baseMoveSpeed;

            speedBoostRoutine = null;
        }


        public void Die()
        {
            if (isDead) return;
            isDead = true;

            // Stop control (Phase 1/3A clarity)
            var mover = GetComponent<TestFirstPersonController>();
            if (mover != null) mover.enabled = false;

            var interactor = GetComponent<CosmereHunt.Interaction.PlayerInteractor>();
            if (interactor != null) interactor.enabled = false;

            Debug.Log("[KandraHealth] Kandra died.");

            // Unregister exactly once
            if (isRegistered && KandraLifeManager.Instance != null)
            {
                KandraLifeManager.Instance.Unregister(this);
                isRegistered = false;
            }
        }
    }
}
