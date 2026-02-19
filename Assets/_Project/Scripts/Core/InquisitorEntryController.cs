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

        [Header("Optional")]
        public GameObject gateObject;          // Gate_InquisitorEntry (whole object)

        public static System.Action OnHuntersReleased;

        private float remaining;
        private bool isHunter;
        private bool releasedFired;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isHunter = (sm != null && sm.SelectedLocalRole != null && sm.SelectedLocalRole.teamType == TeamType.Hunter);

            if (gateObject == null && gateCollider != null)
                gateObject = gateCollider.gameObject;

            remaining = countdownSeconds;
            releasedFired = false;

            if (isHunter)
            {
                // Hunters see countdown + are blocked by gate until release
                if (uiRoot != null) uiRoot.SetActive(true);
                if (gateCollider != null) gateCollider.enabled = true;
                if (gateObject != null) gateObject.SetActive(true);
                UpdateUI();
            }
            else
            {
                // Kandra should never see or be blocked by the entry gate
                if (uiRoot != null) uiRoot.SetActive(false);
                if (gateCollider != null) gateCollider.enabled = false;
                if (gateObject != null) gateObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (MatchStateController.Instance != null && MatchStateController.Instance.matchEnded) return;

            // Always tick the countdown so Kandra-side systems (blessings) can rely on the release event
            if (remaining > 0f)
            {
                remaining -= Time.deltaTime;
                if (remaining < 0f) remaining = 0f;

                if (isHunter)
                    UpdateUI();

                if (remaining <= 0f && !releasedFired)
                {
                    releasedFired = true;

                    // Only affects hunter visuals/physics, but safe to call regardless
                    OpenAndHide();

                    // Fires once for everyone (Kandra included)
                    OnHuntersReleased?.Invoke();
                }
            }

            // Extra safety: Kandra can never be blocked, even if something got toggled
            if (!isHunter)
            {
                if (gateCollider != null) gateCollider.enabled = false;
                if (gateObject != null) gateObject.SetActive(false);
                if (uiRoot != null) uiRoot.SetActive(false);
            }
        }

        private void OpenAndHide()
        {
            // Disable the gate entirely (hunters only care, but harmless otherwise)
            if (gateCollider != null) gateCollider.enabled = false;
            if (gateObject != null) gateObject.SetActive(false);

            // Hide the countdown UI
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
