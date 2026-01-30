using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Tasks
{
    [CreateAssetMenu(menuName = "CosmereHunt/Task Pool", fileName = "TaskPool_")]
    public class TaskPool : ScriptableObject
    {
        public List<TaskDefinition> tasks = new();
    }
}
