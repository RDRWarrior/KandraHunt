using UnityEngine;

namespace CosmereHunt.NPC
{
    public class RoamVolume : MonoBehaviour
    {
        public Collider volume;

        private void Reset()
        {
            volume = GetComponent<Collider>();
        }

        private void Awake()
        {
            if (volume == null) volume = GetComponent<Collider>();
            if (volume != null) volume.isTrigger = true;
        }

        public Vector3 GetRandomPointInside()
        {
            var b = volume.bounds;
            float x = Random.Range(b.min.x, b.max.x);
            float z = Random.Range(b.min.z, b.max.z);
            float y = b.center.y;
            return new Vector3(x, y, z);
        }
    }
}
