using UnityEngine;
using System.Collections;

namespace CosmereHunt.Core
{
    public class SpawnController : MonoBehaviour
    {
        public float hunterDelaySeconds = 15f;

        void Start()
        {
            StartCoroutine(SpawnHuntersDelayed());
        }

        IEnumerator SpawnHuntersDelayed()
        {
            Debug.Log("Hunters will spawn in 15 seconds...");
            yield return new WaitForSeconds(hunterDelaySeconds);
            Debug.Log("Hunters spawned!");
        }
    }
}
