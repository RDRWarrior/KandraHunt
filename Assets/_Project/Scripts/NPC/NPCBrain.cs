using UnityEngine;

namespace CosmereHunt.NPC
{
    public class NPCBrain : MonoBehaviour
    {
        public enum NPCState
        {
            Idle,
            Moving,
            Performing
        }

        [Header("State (Debug)")]
        [SerializeField] private NPCState currentState = NPCState.Idle;

        [Header("Timings")]
        public Vector2 idleTimeRange = new Vector2(2f, 5f);

        private float stateTimer;

        private void Start()
        {
            EnterIdle();
        }

        private void Update()
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f)
            {
                AdvanceState();
            }
        }

        private void AdvanceState()
        {
            switch (currentState)
            {
                case NPCState.Idle:
                    EnterIdle(); // for now, loop idle
                    break;

                case NPCState.Moving:
                    EnterIdle();
                    break;

                case NPCState.Performing:
                    EnterIdle();
                    break;
            }
        }

        private void EnterIdle()
        {
            currentState = NPCState.Idle;
            stateTimer = Random.Range(idleTimeRange.x, idleTimeRange.y);
            Debug.Log($"[NPCBrain] {name} entered IDLE for {stateTimer:F1}s");
        }
    }
}
