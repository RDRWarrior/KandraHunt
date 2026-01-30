using UnityEngine;
using UnityEngine.SceneManagement;

namespace CosmereHunt.Core
{
    /// Singleton-ish holder for selected scenario and match config.
    public class ScenarioManager : MonoBehaviour
    {
        public static ScenarioManager Instance { get; private set; }

        public ScenarioSO SelectedScenario { get; private set; }
        public MatchConfig CurrentMatchConfig { get; private set; }

        public RoleSO SelectedLocalRole { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SelectScenario(ScenarioSO scenario)
        {
            SelectedScenario = scenario;
            CurrentMatchConfig = scenario != null ? MatchConfig.FromScenario(scenario) : null;
        }

        public void ApplyLobbyOverrides(
            float matchLengthSeconds,
            int tasksPerHunted,
            int coinsPerHunter,
            int knifeStabsPerHunter,
            float tinRespawnSeconds,
            float remainsDespawnSeconds)
        {
            if (CurrentMatchConfig == null) return;

            CurrentMatchConfig.matchLengthSeconds = matchLengthSeconds;
            CurrentMatchConfig.tasksPerHunted = tasksPerHunted;
            CurrentMatchConfig.coinsPerHunter = coinsPerHunter;
            CurrentMatchConfig.knifeStabsPerHunter = knifeStabsPerHunter;
            CurrentMatchConfig.tinRespawnSeconds = tinRespawnSeconds;
            CurrentMatchConfig.inspectedRemainsDespawnSeconds = remainsDespawnSeconds;
        }

        public void StartSelectedScenario()
        {
            if (SelectedScenario == null)
            {
                Debug.LogError("ScenarioManager: No scenario selected.");
                return;
            }

            if (string.IsNullOrWhiteSpace(SelectedScenario.sceneName))
            {
                Debug.LogError("ScenarioManager: Scenario sceneName is empty.");
                return;
            }

            SceneManager.LoadScene(SelectedScenario.sceneName);
        }

        public void SelectLocalRole(RoleSO role)
        {
            SelectedLocalRole = role;
        }

        public bool HasSelectedLocalRole()
        {
            return SelectedLocalRole != null;
        }
    }
}
