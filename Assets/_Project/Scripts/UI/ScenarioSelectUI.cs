using UnityEngine;
using UnityEngine.UI;
using CosmereHunt.Core;

namespace CosmereHunt.UI
{
    public class ScenarioSelectUI : MonoBehaviour
    {
        [Header("Scene References")]
        public ScenarioManager scenarioManager;

        [Header("Scenario")]
        public ScenarioSO scenarioToSelect;

        [Header("UI")]
        public Button selectButton;
        public LobbyUI lobbyUI;

        [Header("Panels")]
        public GameObject scenarioSelectPanel;

        private void Reset()
        {
            scenarioManager = FindObjectOfType<ScenarioManager>();
        }

        private void Start()
        {
            if (selectButton != null)
                selectButton.onClick.AddListener(OnSelectScenario);
        }

        private void Awake()
        {
            if (scenarioManager == null)
                scenarioManager = FindObjectOfType<CosmereHunt.Core.ScenarioManager>();
        }

        private void OnSelectScenario()
        {
            if (scenarioManager == null)
            {
                scenarioManager = ScenarioManager.Instance != null
                    ? ScenarioManager.Instance
                    : FindObjectOfType<ScenarioManager>();
            }

            if (scenarioManager == null)
            {
                Debug.LogError("ScenarioSelectUI: ScenarioManager not found in scene.");
                return;
            }
            if (scenarioToSelect == null)
            {
                Debug.LogError("ScenarioSelectUI: scenarioToSelect not assigned.");
                return;
            }

            scenarioManager.SelectScenario(scenarioToSelect);

            // NEW: hide scenario select UI
            if (scenarioSelectPanel != null)
                scenarioSelectPanel.SetActive(false);

            if (lobbyUI != null)
                lobbyUI.ShowForScenario(scenarioToSelect);
        }

    }
}
