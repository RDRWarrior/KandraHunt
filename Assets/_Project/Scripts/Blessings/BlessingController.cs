using UnityEngine;
using CosmereHunt.Core;

namespace CosmereHunt.Blessings
{
    public class BlessingController : MonoBehaviour, IKandraModifiers
    {
        public BlessingSO CurrentBlessing { get; private set; }

        private bool isKandra;
        private bool lockedIn;
        
        public static System.Action<GameObject, BlessingSO> OnBlessingChosen;


        public bool HasChosen => lockedIn;

        [Header("Dev")]
        public bool devTreatAsKandra = false;
        public BlessingSO devForceBlessing;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isKandra =
                sm != null &&
                sm.SelectedLocalRole != null &&
                sm.SelectedLocalRole.teamType == TeamType.Hunted;

            if (!isKandra && !devTreatAsKandra)
            {
                enabled = false;
                return;
            }

            // Dev: allow forcing a blessing without the picker (dummy testing)
            if (devForceBlessing != null)
            {
                ApplyBlessing(devForceBlessing);
            }
        }

        public void ApplyBlessing(BlessingSO blessing)
        {
            if (lockedIn || blessing == null) return;

            CurrentBlessing = blessing;
            lockedIn = true;

            Debug.Log($"[BlessingController] Blessing chosen: {blessing.displayName}");

            OnBlessingChosen?.Invoke(gameObject, blessing);
        }

        public void ApplyRandom(BlessingSO[] pool)
        {
            if (lockedIn || pool == null || pool.Length == 0) return;

            var b = pool[Random.Range(0, pool.Length)];
            ApplyBlessing(b);
        }

        // IKandraModifiers
        public bool AwarenessTrackInquisitors => CurrentBlessing != null && CurrentBlessing.awarenessTrackInquisitors;
        public int KnifeHitsToDie => CurrentBlessing != null ? Mathf.Max(1, CurrentBlessing.potencyKnifeHitsToDie) : 1;
        public float TaskSpeedMultiplier => CurrentBlessing != null ? CurrentBlessing.presenceTaskSpeedMultiplier : 1f;
        public bool ImmuneToReveal => CurrentBlessing != null && CurrentBlessing.stabilityImmuneToReveal;
    }
}
