using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Tasks
{
    public class LocalTaskRunner : MonoBehaviour
    {
        [Header("Config")]
        public TaskPoolSO pool;
        public int tasksToAssign = 7;

        [Header("Runtime")]
        public List<TaskDefinitionSO> assigned = new List<TaskDefinitionSO>();
        public HashSet<TaskDefinitionSO> completed = new HashSet<TaskDefinitionSO>();

        private void Start()
        {
            AssignTasks();
            Debug.Log($"Assigned {assigned.Count} tasks.");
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
