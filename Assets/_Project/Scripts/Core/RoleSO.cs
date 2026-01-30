using UnityEngine;

namespace CosmereHunt.Core
{
    [CreateAssetMenu(menuName = "CosmereHunt/Role", fileName = "Role_")]
    public class RoleSO : ScriptableObject
    {
        [Header("Display")]
        public string displayName = "Role";

        [Header("Team")]
        public TeamType teamType = TeamType.Hunter;

        [Header("Capabilities")]
        public bool canExecute = false;
        public bool canReplace = false;

        [Header("Starting Resources (Hunters)")]
        [Min(0)] public int coins = 0;
        [Min(0)] public int knifeStabs = 0;
    }
}
