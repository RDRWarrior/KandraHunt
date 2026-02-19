using System.Collections;
using UnityEngine;
using CosmereHunt.Core;
using CosmereHunt.Tasks;

namespace CosmereHunt.Combat
{
    /// Spawns once at half of GLOBAL tasks complete.
    /// Then acts as a trigger pickup: Hunter touches -> repairs all knives -> destroys itself.
    public class RepairPowerup : MonoBehaviour
    {
        [Header("Spawn (half tasks)")]
        public bool spawned;
        public bool debugLogs = true;

        [Header("Pickup")]
        public float spinSpeed = 90f;

        private Collider triggerCol;
        private Renderer rend;

        private bool subscribed;
        private Coroutine subscribeRoutine;

        private void Awake()
        {
            triggerCol = GetComponent<Collider>();
            if (triggerCol == null)
            {
                triggerCol = gameObject.AddComponent<SphereCollider>();
                ((SphereCollider)triggerCol).radius = 0.5f;
            }
            triggerCol.isTrigger = true;

            rend = GetComponentInChildren<Renderer>();

            // Start hidden/inactive until half-task event
            SetVisible(false);
            triggerCol.enabled = false;
        }

        private void OnEnable()
        {
            subscribed = false;

            if (subscribeRoutine != null)
                StopCoroutine(subscribeRoutine);

            subscribeRoutine = StartCoroutine(SubscribeWhenReady());
        }

        private void OnDisable()
        {
            Unsubscribe();

            if (subscribeRoutine != null)
            {
                StopCoroutine(subscribeRoutine);
                subscribeRoutine = null;
            }
        }

        private IEnumerator SubscribeWhenReady()
        {
            // Wait until GlobalTaskProgress exists
            while (GlobalTaskProgress.Instance == null)
                yield return null;

            // Subscribe once
            if (!subscribed)
            {
                GlobalTaskProgress.Instance.OnHalfGlobalTasksComplete += HandleHalf;
                subscribed = true;

                if (debugLogs) Debug.Log("[RepairPowerup] Subscribed to GlobalTaskProgress.");
            }
        }

        private void Unsubscribe()
        {
            if (subscribed && GlobalTaskProgress.Instance != null)
            {
                GlobalTaskProgress.Instance.OnHalfGlobalTasksComplete -= HandleHalf;
            }
            subscribed = false;
        }

        private void Update()
        {
            if (!spawned) return;
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        }

        private void HandleHalf()
        {
            if (spawned) return;
            spawned = true;

            SetVisible(true);
            triggerCol.enabled = true;

            if (debugLogs) Debug.Log("[RepairPowerup] Activated (half tasks reached).");
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!spawned) return;

            var sm = ScenarioManager.Instance;
            bool isHunter = sm != null &&
                            sm.SelectedLocalRole != null &&
                            sm.SelectedLocalRole.teamType == TeamType.Hunter;

            if (!isHunter) return;

            if (KnifeRepairSystem.Instance != null)
                KnifeRepairSystem.Instance.RepairAll();

            if (debugLogs) Debug.Log("[RepairPowerup] Picked up -> repaired all knives.");

            Destroy(gameObject);
        }

        private void SetVisible(bool on)
        {
            if (rend != null) rend.enabled = on;
        }
    }
}
