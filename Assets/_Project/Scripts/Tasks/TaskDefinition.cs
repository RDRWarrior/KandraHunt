using UnityEngine;

namespace CosmereHunt.Tasks
{
    [CreateAssetMenu(menuName = "CosmereHunt/Task Definition", fileName = "Task_")]
    public class TaskDefinition : ScriptableObject
    {
        [Header("UI")]
        public string displayName;

        [TextArea]
        public string description;

        [Header("Node requirement")]
        public string requiredNodeId;   // must match InteractableNode.nodeId
    }
}
