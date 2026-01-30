using UnityEngine;

namespace CosmereHunt.Core
{
    [CreateAssetMenu(menuName = "CosmereHunt/Tuning", fileName = "Tuning_")]
    public class TuningSO : ScriptableObject
    {
        [Header("Match")]
        [Min(30)] public float matchLengthSeconds = 600f;

        [Header("Tasks")]
        [Min(1)] public int tasksPerHunted = 7;
        [Min(1f)] public float defaultTaskDurationSeconds = 16f;

        [Header("Hunter Resources")]
        [Min(0)] public int coinsPerHunter = 6;
        [Min(0)] public int knifeStabsPerHunter = 10;

        [Header("Pickups")]
        [Min(1f)] public float tinRespawnSeconds = 32f;

        [Header("Forensics")]
        [Min(1f)] public float inspectedRemainsDespawnSeconds = 45f;
    }
}
