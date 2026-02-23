using UnityEngine;
using CosmereHunt.UI;
using CosmereHunt.Core;
using CosmereHunt.Interaction;

namespace CosmereHunt.Disguise
{
    public class BonesPromptController : MonoBehaviour
    {
        [Header("Prompt")]
        public float showRange = 2.0f;
        public KeyCode inspectKey = KeyCode.L;

        [Header("Debug")]
        public bool debugLogs = false;

        private Transform localPlayer;
        private WorldPrompt prompt;
        private bool isHunter;
        private bool wasVisible;

        private void Awake()
        {
            prompt = GetComponentInChildren<WorldPrompt>(true);
            if (prompt != null) prompt.Hide();
            wasVisible = false;
        }

        private void Start()
        {
            // Role gate: only Hunters should see inspect prompts
            var sm = ScenarioManager.Instance;
            isHunter = (sm != null &&
                        sm.SelectedLocalRole != null &&
                        sm.SelectedLocalRole.teamType == TeamType.Hunter);

            if (!isHunter)
            {
                if (debugLogs) Debug.Log("[BonesPrompt] Not Hunter -> disabling.");
                enabled = false;
                return;
            }

            localPlayer = FindLocalPlayerTransform();
            if (debugLogs) Debug.Log($"[BonesPrompt] Hunter enabled. localPlayer={(localPlayer ? localPlayer.name : "NULL")}");
        }

        private void Update()
        {
            if (prompt == null) return;

            // Scene load order / dev tools safety: reacquire if needed
            if (localPlayer == null)
                localPlayer = FindLocalPlayerTransform();

            if (localPlayer == null)
            {
                // Can't evaluate range; keep hidden.
                if (wasVisible) { prompt.Hide(); wasVisible = false; }
                return;
            }

            float dist = Vector3.Distance(localPlayer.position, transform.position);
            bool shouldShow = dist <= showRange;

            if (shouldShow)
            {
                prompt.SnapAbove(transform);

                // Only refresh when becoming visible (avoids re-setting text every frame)
                if (!wasVisible)
                    prompt.Show($"Press {inspectKey} to Inspect");
            }
            else
            {
                if (wasVisible)
                    prompt.Hide();
            }

            wasVisible = shouldShow;
        }

        private Transform FindLocalPlayerTransform()
        {
            // Multiplayer-safe: local player is explicitly tagged
            var local = Object.FindObjectOfType<CosmereHunt.Core.LocalPlayerTag>(true);
            if (local == null) return null;

            // Prefer the CharacterController root if present
            var cc = local.GetComponentInChildren<CharacterController>(true);
            if (cc != null) return cc.transform;

            return local.transform;
        }
    }
}