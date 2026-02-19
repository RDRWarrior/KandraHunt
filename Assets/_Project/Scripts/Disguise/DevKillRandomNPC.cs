using UnityEngine;
using CosmereHunt.Combat;
using CosmereHunt.Core;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Dev
{
    public class DevKillRandomNPC : MonoBehaviour
    {
        [Header("Input")]
        public KeyCode killKey = KeyCode.K; // press K to kill a random NPC

        [Header("Debug")]
        public bool debugLogs = true;

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (!UnityInput.GetKeyDown(killKey))
                return;

            KillOneNPC();
        }

        private void KillOneNPC()
        {
            // Find all NPCDeathHandlers in scene
            var all = Object.FindObjectsOfType<NPCDeathHandler>(true);
            if (all == null || all.Length == 0)
            {
                if (debugLogs) Debug.Log("[DevKillRandomNPC] No NPCDeathHandler found in scene.");
                return;
            }

            // Pick a random active NPC (skip ones already disabled)
            // Note: NPCDeathHandler itself tracks 'dead' internally; we don't need to read it.
            for (int attempts = 0; attempts < 40; attempts++)
            {
                var npc = all[Random.Range(0, all.Length)];
                if (npc == null) continue;
                if (!npc.gameObject.activeInHierarchy) continue;

                npc.KillToRagdoll();

                if (debugLogs) Debug.Log($"[DevKillRandomNPC] Killed NPC: {npc.name}");
                return;
            }

            if (debugLogs) Debug.Log("[DevKillRandomNPC] Could not find an active NPC to kill.");
        }
    }
}
