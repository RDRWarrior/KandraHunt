using UnityEngine;
using UnityInput = UnityEngine.Input;
using CosmereHunt.Core;

namespace CosmereHunt.Interaction
{
    public class PlayerInteractor : MonoBehaviour
    {
        [Header("Interaction")]
        public float interactRange = 2.5f;
        public KeyCode interactKey = KeyCode.E;

        [Header("UI (optional)")]
        public InteractionUI interactionUI;

        private InteractableNode currentNode;
        private float holdTimer;

        public CosmereHunt.Tasks.LocalTaskRunner taskRunner;
        public CosmereHunt.UI.EndScreenUI endScreenUI;

        private void Update()
        {
            FindNode();

            // Not near anything interactable
            if (currentNode == null)
            {
                holdTimer = 0f;
                if (interactionUI != null)
                {
                    interactionUI.HidePrompt();
                    interactionUI.HideBar();
                    interactionUI.ResetProgress();
                }
                return;
            }

            // Near a node
            if (interactionUI != null)
            {
                interactionUI.ShowPrompt("Hold E to interact");
            }

            // Holding interaction
            if (UnityInput.GetKey(interactKey) && currentNode.CanInteract())
            {
                float speedMult = 1f;

                // Blessing modifier
                var mods = GetComponent<CosmereHunt.Blessings.IKandraModifiers>();
                if (mods != null)
                    speedMult = Mathf.Max(0.01f, mods.TaskSpeedMultiplier);

                // Ensure only Kandra benefit (multiplayer safe)
                var sm = ScenarioManager.Instance;
                bool isKandra =
                    sm != null &&
                    sm.SelectedLocalRole != null &&
                    sm.SelectedLocalRole.teamType == TeamType.Hunted;

                if (!isKandra)
                    speedMult = 1f;

                holdTimer += Time.deltaTime * speedMult;

                if (interactionUI != null)
                {
                    interactionUI.ShowBar();
                    interactionUI.SetProgress01(holdTimer / currentNode.interactionDuration);
                }

                if (holdTimer >= currentNode.interactionDuration)
                {
                    CompleteInteraction();
                }
            }
            else
            {
                // Not holding E (or node not interactable)
                holdTimer = 0f;
                if (interactionUI != null)
                {
                    interactionUI.HideBar();
                    interactionUI.ResetProgress();
                }
            }
        }

        private void FindNode()
        {
            currentNode = null;
            Collider[] hits = Physics.OverlapSphere(transform.position, interactRange);
            foreach (var hit in hits)
            {
                var node = hit.GetComponent<InteractableNode>();
                if (node == null) continue;
                if (!node.CanInteract()) continue;

                // If taskRunner exists, only allow nodes that are currently assigned
                if (taskRunner != null && !taskRunner.IsNodeAssigned(node.nodeId))
                    continue;

                currentNode = node;
                return;
            }
        }

        private void CompleteInteraction()
        {
            bool countedAsTask = false;

            if (taskRunner != null)
            {
                countedAsTask = taskRunner.TryCompleteByNode(currentNode.nodeId);

                if (!countedAsTask)
                {
                    Debug.Log($"Interacted with '{currentNode.nodeId}', but it is not one of your assigned tasks.");

                    holdTimer = 0f;
                    if (interactionUI != null)
                    {
                        interactionUI.HideBar();
                        interactionUI.ResetProgress();
                    }
                    return; // IMPORTANT: do not mark node complete
                }
            }
            else
            {
                // No task system: treat as always successful for now
                countedAsTask = true;
            }

            // Success (either matched task, or no taskRunner)
            currentNode.MarkUsed();
            Debug.Log($"Completed interaction at node: {currentNode.nodeId}");

            if (taskRunner != null && taskRunner.AllComplete())
            {
                Debug.Log("All tasks complete! Ending match via MatchStateController.");
                if (MatchStateController.Instance != null)
                    MatchStateController.Instance.EndMatch(MatchResult.KandraWin);
                else
                    Debug.LogError("PlayerInteractor: MatchStateController.Instance is missing in scene.");
            }

            holdTimer = 0f;
            if (interactionUI != null)
            {
                interactionUI.HideBar();
                interactionUI.ResetProgress();
            }
        }

        // Optional: visualize interact range in Scene view
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactRange);
        }

        public void ForceCancelInteraction()
        {
            // Hard reset any held interaction state
            holdTimer = 0f;
            currentNode = null;

            if (interactionUI != null)
            {
                interactionUI.HideBar();
                interactionUI.ResetProgress();
                interactionUI.HidePrompt();
            }
        }
    }
}
