using UnityEngine;
using UnityEngine.AI;

namespace CosmereHunt.NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NPCMover_NavMesh : MonoBehaviour
    {
        private NavMeshAgent agent;

        // Simple 2-step path support
        private bool hasIntermediate;
        private Vector3 finalDestination;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.stoppingDistance = 0.1f;
            agent.autoBraking = true;

            // These make turning feel less robotic (tweak as desired)
            agent.angularSpeed = 180f;     // lower = wider turns
            agent.acceleration = 12f;      // higher = smoother responsiveness

            SnapToNavMesh();
        }

        private void SnapToNavMesh()
        {
            if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))
                agent.Warp(hit.position);
            else
                Debug.LogWarning($"[NPCMover] {name} could not snap to NavMesh near {transform.position}.");
        }

        public bool IsOnNavMesh => agent != null && agent.isOnNavMesh;

        public void MoveTo(Vector3 position)
        {
            hasIntermediate = false;
            if (!IsOnNavMesh)
            {
                Debug.LogWarning($"[NPCMover] {name} not on NavMesh. MoveTo ignored.");
                return;
            }
            agent.SetDestination(position);
        }

        // NEW: move via an intermediate point to force gentle arcs
        public void MoveVia(Vector3 intermediate, Vector3 final)
        {
            hasIntermediate = true;
            finalDestination = final;

            if (!IsOnNavMesh)
            {
                Debug.LogWarning($"[NPCMover] {name} not on NavMesh. MoveVia ignored.");
                hasIntermediate = false;
                return;
            }

            agent.SetDestination(intermediate);
        }

        private void Update()
        {
            if (!hasIntermediate) return;
            if (!IsOnNavMesh) return;

            // When we reach intermediate, go to final
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.05f)
            {
                hasIntermediate = false;
                agent.SetDestination(finalDestination);
            }
        }

        public bool HasArrived()
        {
            if (!IsOnNavMesh) return false;
            return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
        }
    }
}