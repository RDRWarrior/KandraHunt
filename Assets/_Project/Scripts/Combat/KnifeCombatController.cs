using UnityEngine;
using CosmereHunt.Core;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Combat
{
    public class KnifeCombatController : MonoBehaviour
    {
        [Header("Knife Settings")]
        public float range = 2.2f;
        public float radius = 0.35f;
        public float cooldownSeconds = 0.35f;

        [Header("Durability (NPC kills only)")]
        public int maxDurability = 4;
        public int currentDurability = 4;

        public int KnifeRemaining => currentDurability;

        [Header("Debug")]
        public bool debugLogs = true;

        private float cooldownTimer;
        private Camera cam;
        private bool isHunter;
        private Collider[] myColliders;

        [Header("Physics")]
        public LayerMask hitMask = ~0;


        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isHunter =
                sm != null &&
                sm.SelectedLocalRole != null &&
                sm.SelectedLocalRole.teamType == TeamType.Hunter;

            if (!isHunter)
            {
                enabled = false;
                return;
            }

            cam = GetComponentInChildren<Camera>(true);
            if (cam == null) cam = Camera.main;

            if (sm == null || sm.CurrentMatchConfig == null)
            {
                Debug.LogError("[Knife] Missing ScenarioManager or MatchConfig.");
                enabled = false;
                return;
            }

            int cfg = sm.CurrentMatchConfig.knifeStabsPerHunter;
            maxDurability = Mathf.Max(0, cfg);
            currentDurability = maxDurability;

            myColliders = GetComponentsInChildren<Collider>(true);

            if (KnifeRepairSystem.Instance != null)
                KnifeRepairSystem.Instance.Register(this);

            if (debugLogs) Debug.Log($"[Knife] Ready. Durability={currentDurability}. cam={(cam ? cam.name : "NULL")}");
        }

        private void OnDisable()
        {
            if (KnifeRepairSystem.Instance != null)
                KnifeRepairSystem.Instance.Unregister(this);
        }

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (cooldownTimer > 0f)
                cooldownTimer -= Time.deltaTime;

            if (cooldownTimer > 0f) return;
            if (currentDurability <= 0) return;

            if (UnityInput.GetMouseButtonDown(0))
                TryKnifeHit();
        }

        private void TryKnifeHit()
        {
            if (cam == null) cam = GetComponentInChildren<Camera>(true);
            if (cam == null) return;

            if (currentDurability <= 0)
            {
                if (debugLogs) Debug.Log("[Knife] BROKEN - cannot attack");
                return;
            }

            cooldownTimer = cooldownSeconds;

            Vector3 origin = cam.transform.position;
            Vector3 dir = cam.transform.forward;

            // Visualize the attack volume
            Debug.DrawRay(origin, dir * range, Color.yellow, 1.0f);

            // SphereCastAll is "a tube" forward. Much better than ray+overlap point.
            RaycastHit[] hits = Physics.SphereCastAll(
    origin,
    radius,
    dir,
    range,
    hitMask,
    QueryTriggerInteraction.Ignore
);

            if (hits == null || hits.Length == 0)
            {
                if (debugLogs) Debug.Log("[Knife] Miss (no spherecast hits)");
                return;
            }

            // Sort nearest first
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            // Find the closest VALID target (Kandra > NPC), skipping self + environment
            RaycastHit? bestKandra = null;
            RaycastHit? bestNpc = null;

            for (int i = 0; i < hits.Length; i++)
            {
                var col = hits[i].collider;
                if (col == null) continue;

                // Skip self
                if (myColliders != null)
                {
                    bool self = false;
                    for (int j = 0; j < myColliders.Length; j++)
                        if (col == myColliders[j]) { self = true; break; }
                    if (self) continue;
                }

                // Kandra?
                var kandra = col.GetComponentInParent<KandraHealth>();
                if (kandra != null)
                {
                    bestKandra = hits[i];
                    break; // highest priority, nearest due to sorting
                }

                // NPC?
                var npc = col.GetComponentInParent<NPCDeathHandler>();
                if (npc != null && bestNpc == null)
                {
                    bestNpc = hits[i];
                    // don't break yet; a nearer kandra might appear later, but since sorted, it won't.
                }
            }

            if (bestKandra.HasValue)
            {
                var kandra = bestKandra.Value.collider.GetComponentInParent<KandraHealth>();
                if (debugLogs) Debug.Log($"[Knife] Hit Kandra ({bestKandra.Value.collider.name})");

                bool potencyTarget = false;
                var mods = kandra != null ? kandra.GetComponent<CosmereHunt.Blessings.IKandraModifiers>() : null;
                if (mods != null) potencyTarget = mods.KnifeHitsToDie > 1;

                kandra.TakeKnifeHit();

                if (potencyTarget)
                {
                    // 1) Stun the inquisitor
                    var stun = GetComponent<StunController>();
                    if (stun != null)
                        stun.OnCoinHit(3.2f);

                    // 2) Give the kandra escape speed
                    kandra.ApplySpeedBoost(3.2f, 2f);

                    if (debugLogs)
                        Debug.Log("[Knife] Potency backlash -> Hunter stunned + Kandra speed boost");
                }


                return;
            }


            if (bestNpc.HasValue)
            {
                var npc = bestNpc.Value.collider.GetComponentInParent<NPCDeathHandler>();
                if (debugLogs) Debug.Log($"[Knife] Killed NPC ({bestNpc.Value.collider.name})");
                npc.KillToRagdoll();

                currentDurability--;
                if (currentDurability <= 0 && debugLogs) Debug.Log("[Knife] BROKEN");
                return;
            }

            if (debugLogs)
                Debug.Log($"[Knife] SphereCast hit {hits.Length} colliders but none were Kandra/NPC (environment/self only).");
        }


        private bool IsSelfCollider(Collider c)
        {
            if (c == null || myColliders == null) return false;
            for (int i = 0; i < myColliders.Length; i++)
                if (c == myColliders[i]) return true;
            return false;
        }

        public void RepairToMax()
        {
            currentDurability = maxDurability;
            if (debugLogs) Debug.Log($"[Knife] Repaired to {currentDurability}");
        }
    }
}
