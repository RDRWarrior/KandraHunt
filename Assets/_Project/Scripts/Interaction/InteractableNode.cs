using UnityEngine;

namespace CosmereHunt.Interaction
{
    public class InteractableNode : MonoBehaviour
    {
        [Header("Node Info")]
        public string nodeId;
        public float interactionDuration = 16f;

        [HideInInspector]
        public bool isBusy;

        public bool CanInteract()
        {
            return !isBusy;
        }

        public void SetBusy(bool busy)
        {
            isBusy = busy;
        }
    }
}
