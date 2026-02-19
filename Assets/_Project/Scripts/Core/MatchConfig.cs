using UnityEngine;
using CosmereHunt.Tasks;

namespace CosmereHunt.Core
{
    public class MatchConfig
    {
        public ScenarioSO scenario;

        public float matchLengthSeconds;
        public int tasksPerHunted;
        public float defaultTaskDurationSeconds;

        public int coinsPerHunter;
        public int knifeStabsPerHunter;

        public float tinRespawnSeconds;
        public float inspectedRemainsDespawnSeconds;

        public TaskPoolSO taskPool;

        // Canonical aliases (use these in gameplay code)
        public int KnifeStrikes => knifeStabsPerHunter;
        public int KnifeDurability => knifeStabsPerHunter;

        public static MatchConfig FromScenario(ScenarioSO s)
        {
            var cfg = new MatchConfig();
            cfg.scenario = s;

            var t = s.defaultTuning;
            cfg.matchLengthSeconds = t != null ? t.matchLengthSeconds : 600f;
            cfg.tasksPerHunted = t != null ? t.tasksPerHunted : 7;
            cfg.defaultTaskDurationSeconds = t != null ? t.defaultTaskDurationSeconds : 16f;

            cfg.coinsPerHunter = t != null ? t.coinsPerHunter : (s.hunterRole != null ? s.hunterRole.coins : 6);
            cfg.knifeStabsPerHunter = t != null ? t.knifeStabsPerHunter : (s.hunterRole != null ? s.hunterRole.knifeStabs : 10);

            cfg.tinRespawnSeconds = t != null ? t.tinRespawnSeconds : 32f;
            cfg.inspectedRemainsDespawnSeconds = t != null ? t.inspectedRemainsDespawnSeconds : 45f;

            cfg.taskPool = s.taskPool;
            return cfg;
        }
    }
}
