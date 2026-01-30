using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Tasks
{
    [CreateAssetMenu(menuName = "CosmereHunt/Task Pool", fileName = "TaskPool_")]
    public class TaskPoolSO : ScriptableObject
    {
        public List<TaskDefinitionSO> tasks = new List<TaskDefinitionSO>();
    }
}
