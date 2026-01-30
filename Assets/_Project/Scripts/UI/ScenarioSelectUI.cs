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

        private void Reset()
        {
            scenarioManager = FindObjectOfType<ScenarioManager>();
        }

        private void Start()
        {
            if (selectButton != null)
                selectButton.onClick.AddListener(OnSelectScenario);
        }

        private void OnSelectScenario()
        {
            if (scenarioManager == null)
            {
                Debug.LogError("ScenarioSelectUI: ScenarioManager not assigned.");
                return;
            }
            if (scenarioToSelect == null)
            {
                Debug.LogError("ScenarioSelectUI: scenarioToSelect not assigned.");
                return;
            }

            scenarioManager.SelectScenario(scenarioToSelect);

            if (lobbyUI != null)
                lobbyUI.ShowForScenario(scenarioToSelect);
        }
    }
}
