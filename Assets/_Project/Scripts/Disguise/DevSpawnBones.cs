using UnityEngine;
using CosmereHunt.Core;
using CosmereHunt.Disguise;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Dev
{
    public class DevSpawnBones : MonoBehaviour
    {
        [Header("Input")]
        public KeyCode spawnBonesKey = KeyCode.B;

        [Header("Bones")]
        public GameObject bonesPrefab;

        [Header("Debug")]
        public bool debugLogs = true;

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
                return;

            if (!UnityInput.GetKeyDown(spawnBonesKey))
                return;

            if (bonesPrefab == null)
            {
                if (debugLogs) Debug.LogWarning("[DevSpawnBones] bonesPrefab is not assigned.");
                return;
            }

            Vector3 pos;

            // Prefer camera forward so it's visible
            var cam = GetComponentInChildren<Camera>(true);
            if (cam != null)
                pos = cam.transform.position + cam.transform.forward * 2.0f;
            else
                pos = transform.position + transform.forward * 2.0f;

            // Drop to ground from above
            if (Physics.Raycast(pos + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 10f, ~0, QueryTriggerInteraction.Ignore))
                pos = hit.point + Vector3.up * 0.05f;

            var go = Object.Instantiate(bonesPrefab, pos, Quaternion.identity);
            go.name = "DEV_BONES_SPAWNED";

            if (debugLogs)
                Debug.Log($"[DevSpawnBones] Spawned at {pos} (player {transform.position})");

            // Temporary visibility boost (safe to remove later)
            go.transform.localScale = Vector3.one * 0.75f;
            var rend = go.GetComponentInChildren<Renderer>(true);
            if (rend != null) rend.material.color = Color.green;

            var bones = go.GetComponent<BonesRemains>();
            if (bones != null)
            {
                bones.priorIdentityId = "DEV_TEST";
                bones.droppedAtTime = Time.time;
            }
        }
    }
}
