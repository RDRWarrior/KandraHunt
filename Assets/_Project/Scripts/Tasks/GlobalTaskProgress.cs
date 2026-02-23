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

        private Coroutine bootstrapRoutine;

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
            {
                TryBootstrapTotalAssigned();

                // If ScenarioManager wasn't ready yet, keep retrying until it is.
                if (totalAssigned <= 0 && bootstrapRoutine == null)
                    bootstrapRoutine = StartCoroutine(BootstrapRetry());
            }
        }

        public void ReportAssigned(int count)
        {
            totalAssigned += Mathf.Max(0, count);
            if (debugLogs) Debug.Log($"[GlobalTaskProgress] Assigned +{count} => T={totalAssigned}, C={totalCompleted}, R={Remaining}");
        }

        public void ReportCompleted(int count)
        {
            int remainingBefore = Remaining;
            int add = Mathf.Max(0, count);

            // Only apply up to remaining
            int applied = Mathf.Min(add, remainingBefore);
            if (applied <= 0)
            {
                if (debugLogs) Debug.Log($"[GlobalTaskProgress] Completed ignored (no remaining). T={totalAssigned}, C={totalCompleted}");
                return;
            }

            totalCompleted += applied;

            if (debugLogs)
                Debug.Log($"[GlobalTaskProgress] Completed +{applied} => T={totalAssigned}, C={totalCompleted}, R={Remaining}");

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

        private System.Collections.IEnumerator BootstrapRetry()
        {
            while (totalAssigned <= 0)
            {
                TryBootstrapTotalAssigned();
                yield return new WaitForSeconds(0.25f);
            }

            if (debugLogs)
                Debug.Log($"[GlobalTaskProgress] BootstrapRetry success: totalAssigned={totalAssigned}");

            bootstrapRoutine = null;
        }

        public int Remaining => Mathf.Max(0, totalAssigned - totalCompleted);

        private void TryBootstrapTotalAssigned()
        {
            if (bootstrapped) return;

            // Only bootstrap if we still don't have tasks assigned
            if (totalAssigned > 0)
            {
                bootstrapped = true;
                return;
            }

            var sm = CosmereHunt.Core.ScenarioManager.Instance;
            if (sm == null || sm.CurrentMatchConfig == null)
            {
                if (debugLogs) Debug.LogWarning("[GlobalTaskProgress] Bootstrap skipped: no ScenarioManager/MatchConfig.");
                return; // IMPORTANT: do NOT set bootstrapped yet
            }

            int perKandra = Mathf.Max(0, sm.CurrentMatchConfig.tasksPerHunted);
            int total = perKandra;

            // Later multiplayer: multiply by number of hunted players.
            if (!devAssumeOneKandra)
            {
                // placeholder for later
            }

            ReportAssigned(total);
            bootstrapped = true;

            if (debugLogs) Debug.Log($"[GlobalTaskProgress] Bootstrapped totalAssigned={total} from MatchConfig.");
        }

    }
}
