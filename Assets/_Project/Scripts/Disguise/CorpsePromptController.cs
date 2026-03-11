using UnityEngine;
using CosmereHunt.UI;
using CosmereHunt.Core;
using CosmereHunt.Interaction;

namespace CosmereHunt.Disguise
{
    public class CorpsePromptController : MonoBehaviour
    {
        public float showRange = 2.0f;
        public KeyCode shiftKey = KeyCode.F;
        public bool debugLogs = false;

        private Transform localPlayer;
        private WorldPrompt prompt;
        private bool isKandra;
        private bool wasVisible;

        private void Awake()
        {
            prompt = GetComponentInChildren<WorldPrompt>(true);
            if (prompt != null) prompt.Hide();
            wasVisible = false;
        }

        private void Start()
        {
            // Only Kandra should see shift prompts
            var sm = ScenarioManager.Instance;
            isKandra = (sm != null &&
                        sm.SelectedLocalRole != null &&
                        sm.SelectedLocalRole.teamType == TeamType.Hunted);

            if (!isKandra)
            {
                enabled = false;
                return;
            }

            localPlayer = FindLocalPlayerTransform();
            if (debugLogs) Debug.Log($"[CorpsePrompt] Enabled. localPlayer={(localPlayer ? localPlayer.name : "NULL")}");
        }

        private void Update()
        {
            if (prompt == null) return;

            if (localPlayer == null)
                localPlayer = FindLocalPlayerTransform();

            if (localPlayer == null)
            {
                if (wasVisible) { prompt.Hide(); wasVisible = false; }
                return;
            }

            // Only show prompt if THIS object is actually a corpse target
            var corpseId = GetComponent<CorpseIdentity>();
            if (corpseId == null)
            {
                if (wasVisible) { prompt.Hide(); wasVisible = false; }
                return;
            }

            float dist = Vector3.Distance(localPlayer.position, transform.position);
            bool shouldShow = dist <= showRange;

            if (shouldShow)
            {
                prompt.SnapAbove(transform);

                // Always refresh while in range (prevents “must re-enter” bugs)
                prompt.Show($"Press {shiftKey} to Shift");
            }
            else
            {
                prompt.Hide();
            }

            wasVisible = shouldShow;
        }

        private Transform FindLocalPlayerTransform()
        {
            // Multiplayer-safe: explicitly use LocalPlayerTag
            var local = Object.FindObjectOfType<CosmereHunt.Core.LocalPlayerTag>(true);
            if (local == null) return null;

            // Prefer CharacterController root if present
            var cc = local.GetComponentInChildren<CharacterController>(true);
            if (cc != null) return cc.transform;

            return local.transform;
        }
    }
}
