using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace CosmereHunt.NPC
{
    public class NPCSpawner : MonoBehaviour
    {
        [Header("Prefab")]
        public GameObject npcPrefab;                 // Your NPC_Decoy prefab

        [Header("Counts (Charlie)")]
        public int nobleCount = 16;
        public int servantCount = 8;
        public int guardCount = 4;

        [Header("Spawn Volumes (use RoamVolume colliders)")]
        public RoamVolume[] nobleSpawnVolumes;
        public RoamVolume[] servantSpawnVolumes;
        public RoamVolume[] guardSpawnVolumes;

        [Header("Roam Volumes (assigned to NPCBrain.allowedVolumes)")]
        public RoamVolume[] nobleRoamVolumes;
        public RoamVolume[] servantRoamVolumes;
        public RoamVolume[] guardRoamVolumes;

        [Header("Materials (pill colors)")]
        public Material nobleMaterial;
        public Material servantMaterial;
        public Material guardMaterial;

        [Header("NavMesh")]
        [Tooltip("How far we can search from a sampled point to snap to navmesh.")]
        public float navSampleRadius = 2f;

        [Tooltip("How many tries to find a valid navmesh spawn per NPC before giving up.")]
        public int triesPerNpc = 20;

        [Header("Optional")]
        public Transform spawnedParent; // if null, will create one

        private int runningId = 0;

        private void Start()
        {
            if (npcPrefab == null)
            {
                Debug.LogError("[NPCSpawner] npcPrefab not assigned.");
                return;
            }

            if (spawnedParent == null)
            {
                var go = new GameObject("NPCs_Runtime");
                spawnedParent = go.transform;
            }

            SpawnBatch(NPCArchetype.Noble, nobleCount, nobleSpawnVolumes, nobleRoamVolumes, nobleMaterial);
            SpawnBatch(NPCArchetype.Servant, servantCount, servantSpawnVolumes, servantRoamVolumes, servantMaterial);
            SpawnBatch(NPCArchetype.Guard, guardCount, guardSpawnVolumes, guardRoamVolumes, guardMaterial);
        }

        private void SpawnBatch(
            NPCArchetype type,
            int count,
            RoamVolume[] spawnVolumes,
            RoamVolume[] roamVolumes,
            Material mat)
        {
            if (count <= 0) return;

            if (spawnVolumes == null || spawnVolumes.Length == 0)
            {
                Debug.LogWarning($"[NPCSpawner] No spawnVolumes for {type}. Skipping spawn.");
                return;
            }

            if (roamVolumes == null || roamVolumes.Length == 0)
            {
                Debug.LogWarning($"[NPCSpawner] No roamVolumes for {type}. NPCs will idle only unless prefab already has allowedVolumes set.");
            }

            if (mat == null)
            {
                Debug.LogWarning($"[NPCSpawner] No material for {type}. NPCs will keep prefab material.");
            }

            for (int i = 0; i < count; i++)
            {
                if (!TryPickSpawnPoint(spawnVolumes, out Vector3 pos))
                {
                    Debug.LogWarning($"[NPCSpawner] Failed to find spawn point for {type} (index {i}).");
                    continue;
                }

                var npc = Instantiate(npcPrefab, pos, Quaternion.identity, spawnedParent);
                npc.name = $"{type}_NPC_{runningId:000}";
                runningId++;

                // Assign ID (so corpses have distinct ids)
                var id = npc.GetComponent<NPCId>();
                if (id != null)
                {
                    id.isStatic = false;
                    id.npcId = npc.name; // simple, unique enough for now
                }

                // Assign roam volumes to brain
                var brain = npc.GetComponent<NPCBrain>();
                if (brain != null && roamVolumes != null && roamVolumes.Length > 0)
                {
                    brain.allowedVolumes = roamVolumes;
                }

                // Assign material to renderer (this is what corpse stores + kandra copies)
                if (mat != null)
                {
                    var r = npc.GetComponent<Renderer>();
                    if (r == null) r = npc.GetComponentInChildren<Renderer>(true);
                    if (r != null) r.sharedMaterial = mat;
                }

                // Ensure agent is on navmesh (your mover already snaps in Awake, but prefab instantiation order can vary)
                var agent = npc.GetComponent<NavMeshAgent>();
                if (agent != null)
                {
                    if (NavMesh.SamplePosition(npc.transform.position, out var hit, navSampleRadius, NavMesh.AllAreas))
                        agent.Warp(hit.position);
                }
            }
        }

        private bool TryPickSpawnPoint(RoamVolume[] spawnVolumes, out Vector3 pos)
        {
            pos = Vector3.zero;

            // Try random volumes, random points, then snap to navmesh
            for (int t = 0; t < triesPerNpc; t++)
            {
                var vol = spawnVolumes[Random.Range(0, spawnVolumes.Length)];
                if (vol == null) continue;

                Vector3 candidate = vol.GetRandomPointInside();

                if (NavMesh.SamplePosition(candidate, out var hit, navSampleRadius, NavMesh.AllAreas))
                {
                    pos = hit.position;
                    return true;
                }
            }

            return false;
        }
    }
}