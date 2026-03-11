using UnityEngine;

namespace CosmereHunt.Disguise
{
    public class BonesRemains : MonoBehaviour
    {
        [Header("Identity left behind")]
        public string priorIdentityId;

        [Header("Visual snapshot")]
        public Material identityMaterial;
        public Color identityColor = Color.white;

        [Header("Timing")]
        public float droppedAtTime;

        [Header("Runtime")]
        public bool inspected;
        public float inspectedAtTime;
    }
}