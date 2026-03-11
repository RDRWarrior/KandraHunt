using UnityEngine;
using CosmereHunt.Core;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Disguise
{
    public class KandraDisguiseController : MonoBehaviour
    {
        [Header("Input")]
        public KeyCode shiftKey = KeyCode.F;

        [Header("Range")]
        public float interactRange = 2.0f;

        [Header("Bones")]
        public GameObject bonesPrefab;

        [Header("World Prompt (optional)")]
        public TMPro.TMP_Text worldPromptText; // optional, can be null for now

        [Header("Debug")]
        public bool debugLogs = true;

        private Renderer myRenderer;
        private string currentIdentityId = "KANDRA_BASE";

        [Header("Base Identity (spawn random)")]
        public bool assignRandomBaseOnStart = true;
        public Material nobleMaterial;
        public Material servantMaterial;
        public Material guardMaterial;

        [Header("Bones Placement")]
        public LayerMask groundMask;


        private void Awake()
        {
            myRenderer = GetComponentInChildren<Renderer>(true);
        }

        private void Update()
        {
            // Only active Kandra can shift (multiplayer-safe + supports dev forceTreatAsKandra)
            var kh = GetComponent<KandraHealth>();
            if (kh == null || !kh.IsActiveKandra || kh.isDead)
            {
                ShowPrompt(false, "");
                return;
            }

            // Find nearest corpse or bones
            var targetCorpse = FindNearestCorpse(out float corpseDist);
            var targetBones = FindNearestBones(out float bonesDist);

            bool hasCorpse = targetCorpse != null;
            bool hasBones = targetBones != null;

            // Prefer the nearest of the two
            bool useCorpse = false;
            if (hasCorpse && hasBones) useCorpse = corpseDist <= bonesDist;
            else if (hasCorpse) useCorpse = true;

            if (!hasCorpse && !hasBones)
            {
                ShowPrompt(false, "");
                return;
            }

            if (useCorpse)
                ShowPrompt(true, $"Press {shiftKey} to Shift");
            else
                ShowPrompt(true, $"Press {shiftKey} to Shift");

            if (UnityInput.GetKeyDown(shiftKey))
            {
                if (useCorpse)
                    ShiftIntoCorpse(targetCorpse);
                else
                    ShiftIntoBones(targetBones);
            }
        }

        private CorpseIdentity FindNearestCorpse(out float bestDist)
        {
            bestDist = float.MaxValue;
            CorpseIdentity best = null;

            var hits = Physics.OverlapSphere(transform.position, interactRange, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i];
                if (c == null) continue;

                var corpse = c.GetComponentInParent<CorpseIdentity>();
                if (corpse == null) continue;

                // Prevent shifting into your own body / other players later:
                if (corpse.gameObject == this.gameObject) continue;

                float d = Vector3.Distance(transform.position, corpse.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = corpse;
                }
            }
            return best;
        }

        private BonesRemains FindNearestBones(out float bestDist)
        {
            bestDist = float.MaxValue;
            BonesRemains best = null;

            var hits = Physics.OverlapSphere(transform.position, interactRange, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < hits.Length; i++)
            {
                var c = hits[i];
                if (c == null) continue;

                var bones = c.GetComponentInParent<BonesRemains>();
                if (bones == null) continue;

                float d = Vector3.Distance(transform.position, bones.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = bones;
                }
            }
            return best;
        }

        private void ShiftIntoCorpse(CorpseIdentity corpse)
        {
            if (corpse == null) return;

            DropBones();

            // Apply identity (pill phase: color/material)
            ApplyIdentity(corpse);
            currentIdentityId = string.IsNullOrWhiteSpace(corpse.npcId) ? "NPC_UNKNOWN" : corpse.npcId;

            // Consume corpse (remove body)
            if (debugLogs) Debug.Log($"[KandraDisguise] Shifted into corpse '{currentIdentityId}'. Consuming corpse.");
            Destroy(corpse.gameObject);
        }

        private void ShiftIntoBones(BonesRemains bones)
        {
            if (bones == null) return;

            // Leave bones of our current identity
            DropBones();

            // Restore identity string
            currentIdentityId = string.IsNullOrWhiteSpace(bones.priorIdentityId) ? "UNKNOWN" : bones.priorIdentityId;

            if (myRenderer == null)
                myRenderer = GetComponentInChildren<Renderer>(true);

            if (myRenderer != null)
            {
                if (bones.identityMaterial != null)
                {
                    myRenderer.material = bones.identityMaterial; // apply visual identity
                }
                else
                {
                    myRenderer.material.color = bones.identityColor; // fallback
                }
            }

            if (debugLogs) Debug.Log($"[KandraDisguise] Shifted into bones identity '{currentIdentityId}'.");

            Destroy(bones.gameObject);
        }


        private void DropBones()
        {
            if (bonesPrefab == null) return;

            if (myRenderer == null)
                myRenderer = GetComponentInChildren<Renderer>(true);

            Vector3 spawnPos = transform.position;

            // Raycast only against Ground layer
            if (Physics.Raycast(transform.position + Vector3.up * 1f,
                                Vector3.down,
                                out RaycastHit hit,
                                5f,
                                groundMask,
                                QueryTriggerInteraction.Ignore))
            {
                spawnPos = hit.point + Vector3.up * 0.02f;
            }

            var go = Instantiate(bonesPrefab, spawnPos, Quaternion.identity);

            var bones = go.GetComponent<BonesRemains>();
            if (bones != null)
            {
                bones.priorIdentityId = currentIdentityId;
                bones.droppedAtTime = Time.time;

                if (myRenderer != null)
                {
                    bones.identityMaterial = myRenderer.material;
                    bones.identityColor = myRenderer.material.color;
                }
            }

            if (debugLogs)
                Debug.Log($"[KandraDisguise] Dropped bones for '{currentIdentityId}'.");
        }

        private void ApplyIdentity(CorpseIdentity corpse)
        {
            if (myRenderer == null)
                myRenderer = GetComponentInChildren<Renderer>(true);

            if (myRenderer == null || corpse == null) return;

            if (corpse.identityMaterial != null)
            {
                myRenderer.sharedMaterial = corpse.identityMaterial;
                return;
            }

            // Fallback
            myRenderer.material.color = corpse.identityColor;
        }


        private void ShowPrompt(bool on, string msg)
        {
            if (worldPromptText == null) return;
            worldPromptText.gameObject.SetActive(on);
            if (on) worldPromptText.text = msg;
        }

        private void Start()
        {
            var kh = GetComponent<KandraHealth>();
            if (kh == null || !kh.IsActiveKandra) return;

            if (!assignRandomBaseOnStart) return;

            // If you didn't assign in inspector, try pulling from NPCSpawner
            if (nobleMaterial == null || servantMaterial == null || guardMaterial == null)
            {
                var spawner = FindObjectOfType<CosmereHunt.NPC.NPCSpawner>();
                if (spawner != null)
                {
                    nobleMaterial = spawner.nobleMaterial;
                    servantMaterial = spawner.servantMaterial;
                    guardMaterial = spawner.guardMaterial;
                }
            }

            var pick = Random.Range(0, 3);
            Material m = (pick == 0) ? nobleMaterial : (pick == 1) ? servantMaterial : guardMaterial;

            if (m == null || myRenderer == null)
            {
                Debug.LogWarning("[KandraDisguise] Random base material missing.");
                return;
            }

            myRenderer.material = m;

            currentIdentityId = (pick == 0) ? "NOBLE" : (pick == 1) ? "SERVANT" : "GUARD";
        }
    }
}
