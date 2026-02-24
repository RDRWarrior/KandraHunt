using UnityEngine;

namespace CosmereHunt.NPC
{
    [RequireComponent(typeof(Collider))]
    public class RoamVolume : MonoBehaviour
    {
        [Tooltip("Trigger collider that defines the roam area.")]
        public Collider volume;

        private void Reset()
        {
            volume = GetComponent<Collider>();
        }

        private void Awake()
        {
            if (volume == null)
                volume = GetComponent<Collider>();

            if (volume != null)
                volume.isTrigger = true;
        }

        public Vector3 GetRandomPointInside()
        {
            if (volume == null)
                return transform.position;

            Bounds b = volume.bounds;

            float x = Random.Range(b.min.x, b.max.x);
            float z = Random.Range(b.min.z, b.max.z);

            // Use volume's Y center to avoid floor height mismatches
            float y = b.center.y;

            return new Vector3(x, y, z);
        }
    }
}