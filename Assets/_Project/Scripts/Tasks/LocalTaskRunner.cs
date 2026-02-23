using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Tasks
{
    public class LocalTaskRunner : MonoBehaviour
    {
        [Header("Config (DEV ONLY if no ScenarioManager)")]
        public TaskPoolSO pool;
        public int tasksToAssign = 7;

        [Header("Runtime")]
        public List<TaskDefinitionSO> assigned = new List<TaskDefinitionSO>();
        public HashSet<TaskDefinitionSO> completed = new HashSet<TaskDefinitionSO>();

        public System.Action OnTasksAssigned;
        public System.Action OnTasksChanged;

        private void Start()
        {
            var sm = CosmereHunt.Core.ScenarioManager.Instance;

            // STRICT MODE: if ScenarioManager exists, we MUST use MatchConfig
            if (sm != null)
            {
                if (sm.CurrentMatchConfig == null)
                {
                    Debug.LogError("[LocalTaskRunner] ScenarioManager exists but CurrentMatchConfig is null. " +
                                   "Match cannot start. Did you launch without selecting a scenario?");
                    enabled = false;
                    return;
                }

                // Role gate (Beta-1): Hunters do not receive tasks
                if (sm != null && sm.SelectedLocalRole != null &&
                    sm.SelectedLocalRole.teamType == CosmereHunt.Core.TeamType.Hunter)
                {
                    Debug.Log("[LocalTaskRunner] Hunter role detected. Disabling task assignment.");
                    enabled = false;
                    return;
                }

                // Pull from config
                tasksToAssign = sm.CurrentMatchConfig.tasksPerHunted;

                // Prefer config task pool over inspector-assigned pool
                if (sm.CurrentMatchConfig.taskPool != null)
                    pool = sm.CurrentMatchConfig.taskPool;

                if (pool == null)
                {
                    Debug.LogError("[LocalTaskRunner] No TaskPoolSO available. " +
                                   "Assign it in ScenarioSO (recommended) or in MatchConfig.");
                    enabled = false;
                    return;
                }
            }
            else
            {
                // No ScenarioManager in scene (direct scene play). Inspector values are allowed for dev testing.
                if (pool == null)
                {
                    Debug.LogError("[LocalTaskRunner] No ScenarioManager found AND pool is not assigned in inspector.");
                    enabled = false;
                    return;
                }
            }

            AssignTasks();
            Debug.Log($"[LocalTaskRunner] Assigned {assigned.Count} tasks (tasksToAssign={tasksToAssign}).");
        }


        public void AssignTasks()
        {
            assigned.Clear();
            completed.Clear();

            if (pool == null || pool.tasks == null || pool.tasks.Count == 0)
            {
                Debug.LogError("TaskPoolSO is missing or empty.");
                return;
            }

            // Copy then shuffle
            List<TaskDefinitionSO> temp = new List<TaskDefinitionSO>(pool.tasks);
            for (int i = 0; i < temp.Count; i++)
            {
                int j = Random.Range(i, temp.Count);
                (temp[i], temp[j]) = (temp[j], temp[i]);
            }

            int count = Mathf.Min(tasksToAssign, temp.Count);
            for (int i = 0; i < count; i++)
                assigned.Add(temp[i]);

            if (GlobalTaskProgress.Instance != null)
                GlobalTaskProgress.Instance.ReportAssigned(assigned.Count);

            OnTasksAssigned?.Invoke();
            OnTasksChanged?.Invoke();
        }

        public bool TryCompleteByNode(string nodeId)
        {
            for (int i = 0; i < assigned.Count; i++)
            {
                var t = assigned[i];
                if (t == null) continue;
                if (completed.Contains(t)) continue;

                // Only node-based tasks are completable by node interaction
                if (t.targetType != TaskTargetType.Node) continue;

                // For node tasks, targetId should match InteractableNode.nodeId
                if (t.targetId == nodeId)
                {
                    completed.Add(t);

                    if (GlobalTaskProgress.Instance != null)
                        GlobalTaskProgress.Instance.ReportCompleted(1);

                    OnTasksChanged?.Invoke();
                    Debug.Log($"Task complete: {t.displayName} ({completed.Count}/{assigned.Count})");

                    return true;
                }
            }

            Debug.Log($"No assigned NODE task matches nodeId '{nodeId}' (or it's already completed).");
            return false;
        }

        public bool IsNodeAssigned(string nodeId)
        {
            for (int i = 0; i < assigned.Count; i++)
            {
                var t = assigned[i];
                if (t == null) continue;
                if (completed.Contains(t)) continue;

                if (t.targetType != TaskTargetType.Node) continue;
                if (t.targetId == nodeId) return true;
            }
            return false;
        }


        public bool AllComplete()
        {
            return assigned.Count > 0 && completed.Count >= assigned.Count;
        }
    }
}
