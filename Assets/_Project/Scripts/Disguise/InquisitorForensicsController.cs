using UnityEngine;
using CosmereHunt.Core;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Disguise
{
    public class InquisitorForensicsController : MonoBehaviour
    {
        [Header("Input")]
        public KeyCode inspectKey = KeyCode.L;

        [Header("Range")]
        public float inspectRange = 2.0f;

        [Header("Despawn")]
        public float despawnAfterInspectSeconds = 16f;

        [Header("UI")]
        public ForensicsUI forensicsUI;

        [Header("Dev")]
        public bool devForceEnable = false;

        [Header("Debug")]
        public bool debugLogs = true;

        private bool isHunter;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isHunter = (sm != null && sm.SelectedLocalRole != null && sm.SelectedLocalRole.teamType == TeamType.Hunter);

            if (!isHunter && !devForceEnable)
                enabled = false;

            if (sm != null && sm.CurrentMatchConfig != null)
                despawnAfterInspectSeconds = Mathf.Max(0.1f, sm.CurrentMatchConfig.inspectedRemainsDespawnSeconds);

            if (debugLogs)
                Debug.Log($"[Forensics] Start: ... despawn={despawnAfterInspectSeconds} ...");
        }

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (!UnityInput.GetKeyDown(inspectKey))
                return;

            if (debugLogs)
                Debug.Log("[Forensics] Inspect key pressed.");

            var bones = FindNearestBones();
            if (bones == null)
            {
                if (debugLogs) Debug.Log("[Forensics] No bones in range.");
                return;
            }

            Inspect(bones);
        }

        private BonesRemains FindNearestBones()
        {
            BonesRemains best = null;
            float bestDist = float.MaxValue;

            var hits = Physics.OverlapSphere(transform.position, inspectRange, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                var b = hits[i].GetComponentInParent<BonesRemains>();
                if (b == null) continue;

                float d = Vector3.Distance(transform.position, b.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = b;
                }
            }

            return best;
        }

        private void Inspect(BonesRemains bones)
        {
            float age = Time.time - bones.droppedAtTime;
            string msg = $"Remains age: {age:0.0}s";

            if (forensicsUI != null)
                forensicsUI.Show(msg);

            if (debugLogs)
                Debug.Log($"[Forensics] Inspected bones. Age={age:0.00}s");

            if (!bones.inspected)
            {
                bones.inspected = true;
                bones.inspectedAtTime = Time.time;
                Destroy(bones.gameObject, despawnAfterInspectSeconds);
            }
        }
    }
}
