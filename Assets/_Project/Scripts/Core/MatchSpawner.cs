using UnityEngine;

namespace CosmereHunt.Core
{
    public class MatchSpawner : MonoBehaviour
    {
        [Header("Scene Refs")]
        public Transform[] kandraSpawns;
        public Transform[] inquisitorSpawns;

        [Header("Player")]
        [Tooltip("If null, will auto-find by tag 'Player' or by CharacterController in scene.")]
        public GameObject player;

        private void Start()
        {
            SpawnLocalPlayer();
        }

        public void SpawnLocalPlayer()
        {
            var sm = ScenarioManager.Instance;
            if (sm == null || sm.SelectedLocalRole == null)
            {
                Debug.LogError("[MatchSpawner] ScenarioManager or SelectedLocalRole missing. Spawn aborted.");
                return;
            }

            if (player == null)
            {
                // Preferred: tag your Player_Test as Player
                player = GameObject.FindGameObjectWithTag("Player");

                // Fallback: find something with CharacterController
                if (player == null)
                {
                    var cc = FindObjectOfType<CharacterController>();
                    if (cc != null) player = cc.gameObject;
                }
            }

            if (player == null)
            {
                Debug.LogError("[MatchSpawner] Could not find player object.");
                return;
            }

            Transform chosen = null;

            if (sm.SelectedLocalRole.teamType == TeamType.Hunted)
                chosen = PickSpawn(kandraSpawns);
            else
                chosen = PickSpawn(inquisitorSpawns);

            if (chosen == null)
            {
                Debug.LogError("[MatchSpawner] No spawn points assigned for this role.");
                return;
            }

            TeleportPlayer(player, chosen.position, chosen.rotation);
            ApplyRoleTag(player);

            Debug.Log($"[MatchSpawner] Spawned {sm.SelectedLocalRole.displayName} at {chosen.name}");

            if (sm.CurrentMatchConfig == null)
            {
                Debug.LogError("[MatchSpawner] CurrentMatchConfig missing. Did you start from MainMenuV2?");
                return;
            }
        }

        private void ApplyRoleTag(GameObject p)
        {
            if (p == null) return;

            var sm = ScenarioManager.Instance;
            if (sm == null || sm.SelectedLocalRole == null) return;

            if (sm.SelectedLocalRole.teamType == TeamType.Hunter)
                p.tag = "Inquisitor";
            else
                p.tag = "Untagged";
        }

        private static Transform PickSpawn(Transform[] spawns)
        {
            if (spawns == null || spawns.Length == 0) return null;
            return spawns[Random.Range(0, spawns.Length)];
        }

        private static void TeleportPlayer(GameObject p, Vector3 pos, Quaternion rot)
        {
            var cc = p.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            p.transform.SetPositionAndRotation(pos, rot);

            if (cc != null) cc.enabled = true;
        }
    }
}
