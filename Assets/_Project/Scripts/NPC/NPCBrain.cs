using UnityEngine;
using UnityEngine.AI;

namespace CosmereHunt.NPC
{
    public class NPCBrain : MonoBehaviour
    {
        public enum NPCState { Idle, Moving }

        [Header("Roam Settings")]
        public Vector2 idleTimeRange = new Vector2(1.5f, 4f);

        [Tooltip("How many random samples to try inside a volume before giving up this cycle.")]
        [Range(1, 30)] public int samplesPerMove = 8;

        [Tooltip("If we fail to find a point, wait this long (seconds) before trying again.")]
        [Min(0.1f)] public float failedPickBackoffSeconds = 0.75f;

        [Header("Allowed Areas")]
        public RoamVolume[] allowedVolumes;

        [Header("Debug")]
        public bool debugLogs = false;
        [SerializeField] private NPCState state = NPCState.Idle;

        private float timer;
        private NPCMover_NavMesh mover;

        private void Awake()
        {
            mover = GetComponent<NPCMover_NavMesh>();
        }

        private void Start()
        {
            EnterIdle();
        }

        private void Update()
        {
            // If mover missing, disable brain (Unity will spam warnings otherwise).
            if (mover == null)
            {
                Debug.LogWarning($"[NPCBrain] {name} missing NPCMover_NavMesh. Disabling NPCBrain.");
                enabled = false;
                return;
            }

            switch (state)
            {
                case NPCState.Idle:
                    timer -= Time.deltaTime;
                    if (timer <= 0f)
                        ChooseRandomDestinationAndMove();
                    break;

                case NPCState.Moving:
                    // Slightly more robust arrival: must be “arrived” AND basically stopped.
                    if (mover.HasArrived())
                        EnterIdle();
                    break;
            }
        }

        private void ChooseRandomDestinationAndMove()
        {
            if (!mover.IsOnNavMesh)
            {
                // If agent isn't on navmesh, just idle and try again later.
                EnterIdle();
                return;
            }

            if (allowedVolumes == null || allowedVolumes.Length == 0)
            {
                if (debugLogs) Debug.LogWarning($"[NPCBrain] {name} has no allowedVolumes. Roam aborted.");
                EnterIdle();
                return;
            }

            // Pick a random volume
            var vol = allowedVolumes[Random.Range(0, allowedVolumes.Length)];
            if (vol == null)
            {
                EnterIdle();
                return;
            }

            // Try multiple samples inside the volume to find a valid NavMesh point
            for (int i = 0; i < samplesPerMove; i++)
            {
                Vector3 candidate = vol.GetRandomPointInside();

                // Use a modest maxDistance so we don't “jump” far outside the volume.
                if (NavMesh.SamplePosition(candidate, out var hit, 2f, NavMesh.AllAreas))
                {
                    mover.MoveTo(hit.position);
                    state = NPCState.Moving;

                    if (debugLogs) Debug.Log($"[NPCBrain] {name} roaming in {vol.name} -> {hit.position}");
                    return;
                }
            }

            // Failed to find a point this cycle: back off a moment before trying again.
            if (debugLogs) Debug.Log($"[NPCBrain] {name} failed to find roam point in {vol.name}. Backing off.");
            EnterIdle(failedPickBackoffSeconds);
        }

        private void EnterIdle()
        {
            EnterIdle(Random.Range(idleTimeRange.x, idleTimeRange.y));
        }

        private void EnterIdle(float seconds)
        {
            state = NPCState.Idle;
            timer = Mathf.Max(0.05f, seconds);

            if (debugLogs) Debug.Log($"[NPCBrain] {name} idling for {timer:F1}s");
        }
    }
}
