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

        private void Awake()
        {
            if (scenarioManager == null) scenarioManager = FindObjectOfType<ScenarioManager>();

            if (pickKandraButton != null) pickKandraButton.onClick.AddListener(PickKandra);
            if (pickInquisitorButton != null) pickInquisitorButton.onClick.AddListener(PickInquisitor);

            RefreshLabel();
        }

        public void PickKandra()
        {
            if (!EnsureScenario()) return;

            // Hunted = Kandra
            scenarioManager.SelectLocalRole(scenarioManager.SelectedScenario.huntedRole);
            RefreshLabel();
        }

        public void PickInquisitor()
        {
            if (!EnsureScenario()) return;

            // Hunter = Inquisitor
            scenarioManager.SelectLocalRole(scenarioManager.SelectedScenario.hunterRole);
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (selectedRoleLabel == null || scenarioManager == null) return;

            var role = scenarioManager.SelectedLocalRole;
            selectedRoleLabel.text = role == null
                ? "Role: (none)"
                : $"Role: {role.displayName} ({role.teamType})";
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
