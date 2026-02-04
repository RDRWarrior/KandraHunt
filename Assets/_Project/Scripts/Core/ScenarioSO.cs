using UnityEngine;
using CosmereHunt.Tasks;

namespace CosmereHunt.Core
{
    [CreateAssetMenu(menuName = "CosmereHunt/Scenario", fileName = "Scenario_")]
    public class ScenarioSO : ScriptableObject
    {
        [Header("Display")]
        public string scenarioName = "Scenario Name";

        [Header("Scene")]
        [Tooltip("Scene name must be in Build Settings.")]
        public string sceneName = "Ballroom_Cross_V1";

        [Header("Roles")]
        public RoleSO hunterRole;
        public RoleSO huntedRole;

        [Header("Content")]
        public TaskPoolSO taskPool;

        [Header("Defaults")]
        public TuningSO defaultTuning;
    }
}
