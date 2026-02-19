using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Core
{
    /// Tracks alive Kandra and ends match when all Kandras are dead.
    /// Scene-level (NOT DontDestroyOnLoad).
    public class KandraLifeManager : MonoBehaviour
    {
        public static KandraLifeManager Instance { get; private set; }

        private readonly HashSet<KandraHealth> living = new HashSet<KandraHealth>();
        private bool everHadKandra = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            // Safety for playmode reloads / scene reloads
            living.Clear();
            everHadKandra = false;
        }

        public void Register(KandraHealth kandra)
        {
            if (kandra == null) return;

            bool added = living.Add(kandra);
            if (added)
            {
                everHadKandra = true;
                Debug.Log($"[KandraLifeManager] Register {kandra.name}. Living={living.Count}");
            }
            else
            {
                Debug.Log($"[KandraLifeManager] Register ignored (already tracked): {kandra.name}. Living={living.Count}");
            }
        }

        public void Unregister(KandraHealth kandra)
        {
            if (kandra == null) return;

            bool removed = living.Remove(kandra);
            Debug.Log($"[KandraLifeManager] Unregister {kandra.name} removed={removed}. Living={living.Count} everHadKandra={everHadKandra}");

            // Only end by "caught" if at least one Kandra existed this match.
            if (everHadKandra && living.Count == 0)
            {
                Debug.Log("[KandraLifeManager] Living == 0 -> requesting EndMatch(KandraLoss_Caught)");

                if (MatchStateController.Instance != null && !MatchStateController.Instance.matchEnded)
                {
                    MatchStateController.Instance.EndMatch(MatchResult.KandraLoss_Caught);
                }
            }
        }

        public int LivingCount => living.Count;
    }
}
