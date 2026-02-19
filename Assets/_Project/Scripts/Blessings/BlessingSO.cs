using UnityEngine;

namespace CosmereHunt.Blessings
{
    [CreateAssetMenu(menuName = "CosmereHunt/Blessing", fileName = "Blessing_")]
    public class BlessingSO : ScriptableObject
    {
        [Header("Display")]
        public string displayName = "Blessing";
        [TextArea] public string description;
        public Sprite icon;

        [Header("Awareness")]
        [Tooltip("If true, this Kandra can always see Inquisitor locations (through walls).")]
        public bool awarenessTrackInquisitors = false;

        [Header("Potency")]
        [Tooltip("How many total knife hits this Kandra can take before dying. Normal = 1.")]
        [Min(1)] public int potencyKnifeHitsToDie = 1;

        [Header("Presence")]
        [Tooltip("Multiplies task interaction speed. 1 = normal, 1.25 = 25% faster.")]
        [Min(0.05f)] public float presenceTaskSpeedMultiplier = 1f;

        [Header("Stability")]
        [Tooltip("If true, immune to Hunter reveal/ping powerups (future system).")]
        public bool stabilityImmuneToReveal = false;
    }
}
