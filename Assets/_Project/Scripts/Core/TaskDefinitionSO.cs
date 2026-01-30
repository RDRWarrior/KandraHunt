using UnityEngine;

namespace CosmereHunt.Tasks
{
    [CreateAssetMenu(menuName = "CosmereHunt/Task", fileName = "Task_")]
    public class TaskDefinitionSO : ScriptableObject
    {
        [Header("Identity")]
        public string taskId = "task_id";
        public string displayName = "Task Name";

        [Header("Interaction")]
        [Min(1f)] public float durationSeconds = 16f;
        public TaskTargetType targetType = TaskTargetType.Node;

        [Tooltip("For NPC tasks: the specific NPC identifier (e.g., Noble_01). For Node tasks: optional.")]
        public string targetId = "";

        [Tooltip("Optional hint string shown to the player.")]
        public string locationHint = "";
    }
}
