using CosmereHunt.Blessings;
using CosmereHunt.Core;
using UnityEngine;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Combat
{
    public class InquisitorRevealController : MonoBehaviour
    {
        [Header("Input")]
        public KeyCode revealKey = KeyCode.R;

        [Header("Reveal")]
        public float radius = 18f;
        public float durationSeconds = 4f;

        [Header("Runtime")]
        [SerializeField] private bool hasCharge;

        [Header("Debug")]
        public bool debugLogs = true;

        public bool HasCharge => hasCharge;

        [Header("Physics")]
        public LayerMask hitMask = ~0;

        // Called by ZincVialPowerup
        public bool TryGiveCharge()
        {
            if (hasCharge) return false;
            hasCharge = true;

            if (debugLogs) Debug.Log("[Reveal] Charge acquired.");
            return true;
        }

        private void Update()
        {
            if (!hasCharge) return;

            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (UnityInput.GetKeyDown(revealKey))
            {
                DoReveal();
            }
        }

        private void DoReveal()
        {
            hasCharge = false;

            Collider[] hits = Physics.OverlapSphere(
    transform.position,
    radius,
    hitMask,
    QueryTriggerInteraction.Ignore
);

            int revealed = 0;
            int resisted = 0;

            for (int i = 0; i < hits.Length; i++)
            {
                var kandra = hits[i].GetComponentInParent<CosmereHunt.Core.KandraHealth>();
                if (kandra == null) continue;

                // Only affect ACTIVE Kandras (multiplayer-safe + supports dev dummies via forceTreatAsKandra)
                if (!kandra.IsActiveKandra) continue;

                // Ignore dead bodies / disabled Kandras
                if (kandra.isDead) continue;

                // Stability immunity
                var mods = kandra.GetComponent<IKandraModifiers>();
                if (mods != null && mods.ImmuneToReveal)
                {
                    resisted++;
                    continue;
                }

                // Apply reveal outline
                var revealVisual = kandra.GetComponent<KandraRevealVisual>();
                if (revealVisual == null)
                    revealVisual = kandra.gameObject.AddComponent<KandraRevealVisual>();

                revealVisual.RevealForSeconds(durationSeconds);
                revealed++;
            }

            if (debugLogs)
                Debug.Log($"[Reveal] Pulse used. Revealed={revealed}, Resisted(Stability)={resisted}");

            // IMPORTANT: this matches your RevealPulseSystem API
            RevealPulseSystem.NotifyRevealConsumed();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
