using UnityEngine;
using CosmereHunt.NPC;
using CosmereHunt.Combat;

namespace CosmereHunt.Disguise
{
    public class CorpseSpawnSystem : MonoBehaviour
    {
        [Header("Prefab")]
        public GameObject corpsePrefab;

        [Header("Debug")]
        public bool debugLogs = true;

        private void OnEnable()
        {
            NPCDeathHandler.OnNPCDied -= HandleNPCDied;
            NPCDeathHandler.OnNPCDied += HandleNPCDied;
        }

        private void OnDisable()
        {
            NPCDeathHandler.OnNPCDied -= HandleNPCDied;
        }

        private void HandleNPCDied(NPCDeathHandler deadNpc)
        {
            if (deadNpc == null) return;

            // OPTION 1: If the NPC stays in-scene as the corpse (fallback mode),
            // do NOT spawn an extra corpse prefab.
            if (deadNpc.ragdollPrefab == null)
            {
                if (debugLogs) Debug.Log("[CorpseSpawnSystem] NPC uses fallback corpse-in-place. No prefab spawned.");
                return;
            }

            if (corpsePrefab == null) return;

            // existing spawn code continues here...
        }
    }
}
