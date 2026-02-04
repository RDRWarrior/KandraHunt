using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CosmereHunt.Core;

namespace CosmereHunt.UI
{
    public class RolePickUI : MonoBehaviour
    {
        [Header("Refs")]
        public ScenarioManager scenarioManager;

        [Header("UI")]
        public Button pickKandraButton;
        public Button pickInquisitorButton;

        [Header("Optional UI Feedback")]
        public TMP_Text selectedRoleLabel;

        [Header("Selection Visuals")]
        public GameObject kandraSelectedGlow;
        public GameObject inquisitorSelectedGlow;


        private void Awake()
        {
            if (scenarioManager == null) scenarioManager = FindObjectOfType<ScenarioManager>();

            if (pickKandraButton != null) pickKandraButton.onClick.AddListener(PickKandra);
            if (pickInquisitorButton != null) pickInquisitorButton.onClick.AddListener(PickInquisitor);

            RefreshUI();
        }

        public void PickKandra()
        {
            if (!EnsureScenario()) return;

            // Hunted = Kandra
            scenarioManager.SelectLocalRole(scenarioManager.SelectedScenario.huntedRole);
            RefreshUI();
        }

        public void PickInquisitor()
        {
            if (!EnsureScenario()) return;

            // Hunter = Inquisitor
            scenarioManager.SelectLocalRole(scenarioManager.SelectedScenario.hunterRole);
            RefreshUI();
        }

        private void RefreshUI()
        {
            // Update label (optional; you currently don't assign it, so it will do nothing)
            if (selectedRoleLabel != null && scenarioManager != null)
            {
                var role = scenarioManager.SelectedLocalRole;
                selectedRoleLabel.text = role == null
                    ? "Role: (none)"
                    : $"Role: {role.displayName} ({role.teamType})";
            }

            // Update glow visuals
            if (scenarioManager == null || scenarioManager.SelectedScenario == null)
            {
                if (kandraSelectedGlow != null) kandraSelectedGlow.SetActive(false);
                if (inquisitorSelectedGlow != null) inquisitorSelectedGlow.SetActive(false);
                return;
            }

            bool kandraSelected = scenarioManager.SelectedLocalRole == scenarioManager.SelectedScenario.huntedRole;
            bool inquisitorSelected = scenarioManager.SelectedLocalRole == scenarioManager.SelectedScenario.hunterRole;

            if (kandraSelectedGlow != null) kandraSelectedGlow.SetActive(kandraSelected);
            if (inquisitorSelectedGlow != null) inquisitorSelectedGlow.SetActive(inquisitorSelected);
        }

        private bool EnsureScenario()
        {
            if (scenarioManager == null)
            {
                Debug.LogError("[RolePickUI] ScenarioManager missing.");
                return false;
            }
            if (scenarioManager.SelectedScenario == null)
            {
                Debug.LogError("[RolePickUI] No scenario selected yet.");
                return false;
            }
            if (scenarioManager.SelectedScenario.hunterRole == null || scenarioManager.SelectedScenario.huntedRole == null)
            {
                Debug.LogError("[RolePickUI] ScenarioSO missing hunterRole/huntedRole assignments.");
                return false;
            }
            return true;
        }
    }
}
