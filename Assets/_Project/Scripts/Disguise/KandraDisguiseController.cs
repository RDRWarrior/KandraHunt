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

            DropBones();

            // Restore base / previous identity for now
            currentIdentityId = string.IsNullOrWhiteSpace(bones.priorIdentityId) ? "UNKNOWN" : bones.priorIdentityId;

            if (debugLogs) Debug.Log($"[KandraDisguise] Shifted into bones identity '{currentIdentityId}'. Consuming bones.");

            // Consume the bones used for shifting so you can't spam and so evidence count stays stable
            Destroy(bones.gameObject);
        }


        private void DropBones()
        {
            if (bonesPrefab == null) return;

            var go = Instantiate(bonesPrefab, transform.position, transform.rotation);
            var bones = go.GetComponent<BonesRemains>();
            if (bones != null)
            {
                bones.priorIdentityId = currentIdentityId;
                bones.droppedAtTime = Time.time;
            }

            if (debugLogs) Debug.Log($"[KandraDisguise] Dropped bones for '{currentIdentityId}'.");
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
    }
}
