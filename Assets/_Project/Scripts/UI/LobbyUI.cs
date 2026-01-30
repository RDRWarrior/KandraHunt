using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CosmereHunt.Core;

namespace CosmereHunt.UI
{
    public class LobbyUI : MonoBehaviour
    {
        [Header("Refs")]
        public ScenarioManager scenarioManager;

        [Header("Panels")]
        public GameObject lobbyPanel;

        [Header("Labels")]
        public TMP_Text scenarioNameText;

        [Header("Controls")]
        public TMP_InputField matchSecondsInput;
        public TMP_InputField tasksInput;
        public TMP_InputField coinsInput;
        public TMP_InputField knifeInput;
        public TMP_InputField tinRespawnInput;
        public TMP_InputField remainsDespawnInput;

        public Button startButton;

        private void Awake()
        {
            if (lobbyPanel != null)
                lobbyPanel.SetActive(false);

            if (startButton != null)
                startButton.onClick.AddListener(OnStart);
        }

        public void ShowForScenario(ScenarioSO scenario)
        {
            if (scenarioManager == null) scenarioManager = FindObjectOfType<ScenarioManager>();
            if (scenarioManager == null) { Debug.LogError("LobbyUI: ScenarioManager missing."); return; }

            var cfg = scenarioManager.CurrentMatchConfig;
            if (cfg == null) { Debug.LogError("LobbyUI: MatchConfig missing."); return; }

            if (scenarioNameText != null) scenarioNameText.text = scenario.scenarioName;

            // Fill defaults (seconds)
            if (matchSecondsInput != null) matchSecondsInput.text = Mathf.RoundToInt(cfg.matchLengthSeconds).ToString();
            if (tasksInput != null) tasksInput.text = cfg.tasksPerHunted.ToString();
            if (coinsInput != null) coinsInput.text = cfg.coinsPerHunter.ToString();
            if (knifeInput != null) knifeInput.text = cfg.knifeStabsPerHunter.ToString();
            if (tinRespawnInput != null) tinRespawnInput.text = Mathf.RoundToInt(cfg.tinRespawnSeconds).ToString();
            if (remainsDespawnInput != null) remainsDespawnInput.text = Mathf.RoundToInt(cfg.inspectedRemainsDespawnSeconds).ToString();

            if (lobbyPanel != null) lobbyPanel.SetActive(true);
        }

        private void OnStart()
        {
            if (scenarioManager == null) { Debug.LogError("LobbyUI: ScenarioManager missing."); return; }
            var cfg = scenarioManager.CurrentMatchConfig;
            if (cfg == null) { Debug.LogError("LobbyUI: MatchConfig missing."); return; }

            if (scenarioManager.SelectedLocalRole == null)
            {
                Debug.LogError("LobbyUI: No role selected. Pick Kandra or Inquisitor before starting.");
                return;
            }

            // Parse overrides safely
            float matchSec = ParseFloat(matchSecondsInput, cfg.matchLengthSeconds);
            int tasks = ParseInt(tasksInput, cfg.tasksPerHunted);
            int coins = ParseInt(coinsInput, cfg.coinsPerHunter);
            int knife = ParseInt(knifeInput, cfg.knifeStabsPerHunter);
            float tin = ParseFloat(tinRespawnInput, cfg.tinRespawnSeconds);
            float remains = ParseFloat(remainsDespawnInput, cfg.inspectedRemainsDespawnSeconds);

            scenarioManager.ApplyLobbyOverrides(matchSec, tasks, coins, knife, tin, remains);
            scenarioManager.StartSelectedScenario();
        }

        private static int ParseInt(TMP_InputField field, int fallback)
        {
            if (field == null) return fallback;
            return int.TryParse(field.text, out var v) ? v : fallback;
        }

        private static float ParseFloat(TMP_InputField field, float fallback)
        {
            if (field == null) return fallback;
            return float.TryParse(field.text, out var v) ? v : fallback;
        }
    }
}
