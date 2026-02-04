using UnityEngine;

namespace CosmereHunt.NPC
{
    public class NPCId : MonoBehaviour
    {
        [Header("Identity")]
        public string npcId = "NPC_01";

        [Tooltip("Static = Type 1 (task anchor). False = Type 2 (roaming NPC).")]
        public bool isStatic = false;
    }
}
