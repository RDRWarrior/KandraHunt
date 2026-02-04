using UnityEngine;
using TMPro;

namespace CosmereHunt.Core
{
    public class InquisitorEntryController : MonoBehaviour
    {
        [Header("Config")]
        public float countdownSeconds = 15f;

        [Header("Refs")]
        public Collider gateCollider;          // Gate_InquisitorEntry
        public GameObject uiRoot;              // Panel_InquisitorCountdown (optional)
        public TMP_Text countdownText;         // Txt_InquisitorCountdown

        private float remaining;
        private bool isHunter;

        public GameObject gateObject;  // Gate_InquisitorEntry (whole object)

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isHunter = (sm != null && sm.SelectedLocalRole != null && sm.SelectedLocalRole.teamType == TeamType.Hunter);

            if (!isHunter)
            {
                // Kandra (or no role) should not see this UI; don't touch the gate
                if (uiRoot != null) uiRoot.SetActive(false);
                return;
            }

            if (gateObject == null && gateCollider != null)
                gateObject = gateCollider.gameObject;


            remaining = countdownSeconds;

            if (uiRoot != null) uiRoot.SetActive(true);
            if (gateCollider != null) gateCollider.enabled = true;

            UpdateUI();
        }

        private void Update()
        {
            if (!isHunter)
            {
                // Kandra should never be blocked by the entry gate
                if (gateCollider != null) gateCollider.enabled = false;
                if (gateObject != null) gateObject.SetActive(false);
                if (uiRoot != null) uiRoot.SetActive(false);
                return;
            }
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded) return;

            if (remaining <= 0f) return;

            remaining -= Time.deltaTime;
            if (remaining < 0f) remaining = 0f;

            UpdateUI();

            if (remaining <= 0f)
            {
                OpenAndHide();
            }
        }

        private void OpenAndHide()
        {
            if (gateObject != null) gateObject.SetActive(true);
            if (gateCollider != null) gateCollider.enabled = true;

            // Hide the countdown UI entirely
            if (uiRoot != null) uiRoot.SetActive(false);
        }

        private void UpdateUI()
        {
            if (countdownText == null) return;
            int sec = Mathf.CeilToInt(remaining);
            countdownText.text = $"Entry in {sec}s";
        }
    }
}
