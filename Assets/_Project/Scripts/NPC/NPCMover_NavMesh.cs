using UnityEngine;
using UnityEngine.AI;

namespace CosmereHunt.NPC
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class NPCMover_NavMesh : MonoBehaviour
    {
        private NavMeshAgent agent;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.stoppingDistance = 0.1f;
            agent.autoBraking = true;

            SnapToNavMesh();
        }

        private void SnapToNavMesh()
        {
            // Ensures the NPC starts on the main NavMesh, not floating / not on an island.
            if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))
            {
                agent.Warp(hit.position);
            }
            else
            {
                Debug.LogWarning($"[NPCMover] {name} could not snap to NavMesh near {transform.position}.");
            }
        }

        public bool IsOnNavMesh => agent != null && agent.isOnNavMesh;

        public void MoveTo(Vector3 position)
        {
            if (!IsOnNavMesh)
            {
                Debug.LogWarning($"[NPCMover] {name} not on NavMesh. MoveTo ignored.");
                return;
            }
            agent.SetDestination(position);
        }

        public bool HasArrived()
        {
            if (!IsOnNavMesh) return false;
            return !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
        }
    }
}
