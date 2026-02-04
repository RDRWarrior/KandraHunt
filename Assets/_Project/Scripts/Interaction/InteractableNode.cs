using UnityEngine;

namespace CosmereHunt.Interaction
{
    public class InteractableNode : MonoBehaviour
    {
        [Header("Node Info")]
        public string nodeId;
        public float interactionDuration = 16f;

        [Header("Reuse Rules")]
        [Tooltip("If true, this node can only be completed once (Alpha-style).")]
        public bool singleUse = true;

        [Tooltip("Optional cooldown after use. 0 = no cooldown.")]
        public float cooldownSeconds = 0f;

        [HideInInspector] public bool isBusy;

        private float busyUntilTime;

        public bool CanInteract()
        {
            if (!isBusy) return true;

            // If we're in cooldown mode, auto-release after time
            if (cooldownSeconds > 0f && Time.time >= busyUntilTime)
            {
                isBusy = false;
                return true;
            }

            return false;
        }

        public void MarkUsed()
        {
            if (singleUse)
            {
                isBusy = true; // forever (by design)
                return;
            }

            // Not single-use: apply cooldown if any; otherwise don't block at all.
            if (cooldownSeconds > 0f)
            {
                isBusy = true;
                busyUntilTime = Time.time + cooldownSeconds;
            }
            else
            {
                isBusy = false;
            }
        }
    }
}
