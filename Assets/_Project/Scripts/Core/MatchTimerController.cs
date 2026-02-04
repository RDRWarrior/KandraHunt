using UnityEngine;
using TMPro;

namespace CosmereHunt.Core
{
    public class MatchTimerController : MonoBehaviour
    {
        [Header("UI")]
        public GameObject timerRoot;   // optional parent
        public TMP_Text timerText;     // TMP text showing mm:ss

        [Header("Visibility")]
        public bool showForHuntersToo = true; // set false if you only want Kandra to see it

        private float remaining;
        private bool running;

        [Header("Entry Delay")]
        public bool addInquisitorEntryDelay = true;

        [Header("Urgency")]
        public float dangerSeconds = 16f;
        public Color normalColor = Color.white;
        public Color dangerColor = Color.red;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            if (sm == null || sm.CurrentMatchConfig == null)
            {
                Debug.LogError("[MatchTimerController] Missing MatchConfig. Did you start from MainMenuV2?");
                enabled = false;
                return;
            }

            // Optional visibility rule
            if (!showForHuntersToo && sm.SelectedLocalRole != null && sm.SelectedLocalRole.teamType == TeamType.Hunter)
            {
                if (timerRoot != null) timerRoot.SetActive(false);
                enabled = false;
                return;
            }

            remaining = sm.CurrentMatchConfig.matchLengthSeconds;

            if (addInquisitorEntryDelay)
            {
                var entry = FindObjectOfType<InquisitorEntryController>();
                if (entry != null)
                    remaining += entry.countdownSeconds;
            }

            running = true;

            if (timerRoot != null) timerRoot.SetActive(true);
            UpdateUI();
        }

        private void Update()
        {
            if (!running) return;

            // Stop ticking if match already ended (win/loss)
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded)
            {
                // Hide timer UI when match ends so it can't block EndScreen clicks
                if (timerRoot != null) timerRoot.SetActive(false);
                enabled = false;
                return;
            }

            remaining -= Time.deltaTime;
            if (remaining < 0f) remaining = 0f;

            UpdateUI();

            if (remaining <= 0f)
            {
                running = false;

                Debug.Log("[MatchTimerController] TIMEOUT -> KandraLoss_Time");

                // Kandra lose if time runs out
                if (MatchStateController.Instance != null)

                    MatchStateController.Instance.EndMatch(MatchResult.KandraLoss_Time);
                else
                    Debug.LogError("[MatchTimerController] No MatchStateController in scene.");
            }
        }

        private void UpdateUI()
        {
            if (timerText == null) return;

            int sec = Mathf.CeilToInt(remaining);
            int m = sec / 60;
            int s = sec % 60;

            timerText.text = $"{m:00}:{s:00}";

            // Color change at danger threshold
            timerText.color = (remaining <= dangerSeconds) ? dangerColor : normalColor;
        }
    }
}
