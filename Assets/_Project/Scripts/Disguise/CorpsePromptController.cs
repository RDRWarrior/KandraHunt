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

            // Dev support: if Player_Test is forcing Kandra, still allow.
            var kh = FindObjectOfType<KandraHealth>();
            if (!isKandra && kh != null && kh.forceTreatAsKandra)
                isKandra = true;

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
                if (!wasVisible)
                    prompt.Show($"Press {shiftKey} to Shift");
            }
            else
            {
                if (wasVisible) prompt.Hide();
            }

            wasVisible = shouldShow;
        }

        private Transform FindLocalPlayerTransform()
        {
            // Local player = the one with PlayerInteractor (your current controllable actor)
            var interactors = Object.FindObjectsOfType<PlayerInteractor>(true);
            for (int i = 0; i < interactors.Length; i++)
            {
                var pi = interactors[i];
                if (pi == null) continue;
                if (!pi.gameObject.activeInHierarchy) continue;

                var cc = pi.GetComponent<CharacterController>();
                if (cc != null) return cc.transform;

                return pi.transform;
            }
            return null;
        }
    }
}
