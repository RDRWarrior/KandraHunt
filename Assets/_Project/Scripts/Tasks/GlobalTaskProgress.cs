using UnityEngine;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Tasks
{
    public class GlobalTaskProgress : MonoBehaviour
    {
        public static GlobalTaskProgress Instance { get; private set; }

        [Header("Debug")]
        public bool debugLogs = true;

        [Header("DEV: force progress")]
        public bool devAllowForceComplete = true;
        public KeyCode devCompleteOneKey = KeyCode.T;

        private int totalAssigned;
        private int totalCompleted;
        private bool halfFired;

        public System.Action OnHalfGlobalTasksComplete;

        [Header("Bootstrap (DEV)")]
        public bool devBootstrapFromMatchConfig = true;
        public bool devAssumeOneKandra = true; // single-player dev assumption
        private bool bootstrapped;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Update()
        {
            if (!devAllowForceComplete) return;

            if (UnityInput.GetKeyDown(devCompleteOneKey))
            {
                ReportCompleted(1);
            }
        }

        private void Start()
        {
            if (devBootstrapFromMatchConfig)
                TryBootstrapTotalAssigned();
        }

        public void ReportAssigned(int count)
        {
            totalAssigned += Mathf.Max(0, count);
            if (debugLogs) Debug.Log($"[GlobalTaskProgress] Assigned +{count} => T={totalAssigned}, C={totalCompleted}, R={Remaining}");
        }

        public void ReportCompleted(int count)
        {
            totalCompleted += Mathf.Max(0, count);
            totalCompleted = Mathf.Clamp(totalCompleted, 0, totalAssigned);

            if (debugLogs) Debug.Log($"[GlobalTaskProgress] Completed +{count} => T={totalAssigned}, C={totalCompleted}, R={Remaining}");

            CheckHalfThreshold();
        }

        private void CheckHalfThreshold()
        {
            if (halfFired) return;
            int half = Mathf.CeilToInt(totalAssigned / 2f);

            if (totalCompleted >= half && totalAssigned > 0)
            {
                halfFired = true;

                if (debugLogs)
                    Debug.Log($"[GlobalTaskProgress] HALF reached! C={totalCompleted} >= ceil(T/2)={half}. (R={Remaining})");

                OnHalfGlobalTasksComplete?.Invoke();
            }
        }

        public int Remaining => Mathf.Max(0, totalAssigned - totalCompleted);

        private void TryBootstrapTotalAssigned()
        {
            if (bootstrapped) return;
            bootstrapped = true;

            // Only bootstrap if we still don't have tasks assigned
            if (totalAssigned > 0) return;

            var sm = CosmereHunt.Core.ScenarioManager.Instance;
            if (sm == null || sm.CurrentMatchConfig == null)
            {
                if (debugLogs) Debug.LogWarning("[GlobalTaskProgress] Bootstrap skipped: no ScenarioManager/MatchConfig.");
                return;
            }

            int perKandra = Mathf.Max(0, sm.CurrentMatchConfig.tasksPerHunted);
            int total = perKandra;

            // Later multiplayer: multiply by number of hunted players.
            if (!devAssumeOneKandra)
            {
                // placeholder for later
            }

            ReportAssigned(total);

            if (debugLogs) Debug.Log($"[GlobalTaskProgress] Bootstrapped totalAssigned={total} from MatchConfig.");
        }

    }
}
