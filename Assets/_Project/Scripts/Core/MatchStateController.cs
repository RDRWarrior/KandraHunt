using UnityEngine;
using CosmereHunt.Tasks;
using CosmereHunt.UI;

namespace CosmereHunt.Core
{
    public enum MatchResult
    {
        None = 0,
        KandraWin = 1,
        KandraLoss_Time = 2,
        // (future) KandraLoss_AllEliminated = 3,
        // (future) InquisitorWin = 4,
    }

    /// Owns match lifecycle: Active -> Ended. Central place to trigger Win/Loss UI and freeze input.
    public class MatchStateController : MonoBehaviour
    {
        public static MatchStateController Instance { get; private set; }

        [Header("Refs (optional)")]
        public EndScreenUI endScreenUI;
        public LocalTaskRunner taskRunner;

        [Header("State (runtime)")]
        public bool matchEnded;
        public MatchResult result = MatchResult.None;

        [Header("Optional HUD Roots to Hide")]
        public GameObject[] hudRootsToHide;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // Auto-wire if not assigned in inspector
            if (endScreenUI == null) endScreenUI = FindObjectOfType<EndScreenUI>();
            if (taskRunner == null) taskRunner = FindObjectOfType<LocalTaskRunner>();
        }

        /// Call this exactly once per match outcome.
        public void EndMatch(MatchResult r)
        {
            if (matchEnded) return;

            matchEnded = true;
            Debug.Log($"[MatchStateController] EndMatch called by: {UnityEngine.StackTraceUtility.ExtractStackTrace()}");
            result = r;

            if (hudRootsToHide != null)
            {
                for (int i = 0; i < hudRootsToHide.Length; i++)
                    if (hudRootsToHide[i] != null) hudRootsToHide[i].SetActive(false);
            }

            Debug.Log($"[MatchStateController] EndMatch: {result}");

            // Freeze gameplay (simple version for now)
            // You can refine later by disabling specific components instead of timeScale.
            Time.timeScale = 0f;

            // Show end UI
            if (endScreenUI != null)
            {
                endScreenUI.ShowResult(result);
            }
            else
            {
                Debug.LogError("[MatchStateController] No EndScreenUI found.");
            }
        }
    }
}
