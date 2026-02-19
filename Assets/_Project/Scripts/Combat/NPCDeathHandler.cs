using System;
using UnityEngine;
using UnityEngine.AI;

namespace CosmereHunt.Combat
{
    public class NPCDeathHandler : MonoBehaviour
    {
        public static event Action<NPCDeathHandler> OnNPCDied;

        [Header("Optional: assign later for real ragdoll")]
        public GameObject ragdollPrefab;

        private bool dead;

        public void KillToRagdoll()
        {
            if (dead) return;
            dead = true;

            // Attach identity payload for disguise system (works for fallback corpse-in-place mode)
            var corpseId = GetComponent<CosmereHunt.Disguise.CorpseIdentity>();
            if (corpseId == null)
                corpseId = gameObject.AddComponent<CosmereHunt.Disguise.CorpseIdentity>();

            // Copy NPCId
            var id = GetComponent<CosmereHunt.NPC.NPCId>();
            corpseId.npcId = id != null ? id.npcId : "";

            // Snapshot visual (pill phase): store full material identity
            var r = GetComponent<Renderer>();
            if (r == null) r = GetComponentInChildren<Renderer>(true);

            if (r != null)
            {
                // Save the actual material reference
                corpseId.identityMaterial = r.sharedMaterial;

                // Fallback color (used if material missing later)
                if (corpseId.identityMaterial != null)
                    corpseId.identityColor = corpseId.identityMaterial.color;
                else
                    corpseId.identityColor = r.material.color;

                // IMPORTANT:
                // Reapply it immediately so death physics / instancing doesn't turn the corpse white
                if (corpseId.identityMaterial != null)
                    r.sharedMaterial = corpseId.identityMaterial;
            }


            OnNPCDied?.Invoke(this);

            var agent = GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = false;

            var brain = GetComponent<CosmereHunt.NPC.NPCBrain>();
            if (brain != null) brain.enabled = false;

            var mover = GetComponent<CosmereHunt.NPC.NPCMover_NavMesh>();
            if (mover != null) mover.enabled = false;

            if (ragdollPrefab != null)
            {
                Instantiate(ragdollPrefab, transform.position, transform.rotation);
                gameObject.SetActive(false);
                return;
            }

            var rb = GetComponent<Rigidbody>();
            if (rb == null) rb = gameObject.AddComponent<Rigidbody>();
            rb.mass = 60f;

            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = false;
        }
    }
}
