using System.Collections.Generic;
using UnityEngine;

namespace CosmereHunt.Combat
{
    /// Scene-level registry so one pickup can repair all Inquisitor knives.
    public class KnifeRepairSystem : MonoBehaviour
    {
        public static KnifeRepairSystem Instance { get; private set; }

        private readonly HashSet<KnifeCombatController> knives = new HashSet<KnifeCombatController>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Register(KnifeCombatController knife)
        {
            if (knife == null) return;
            knives.Add(knife);
        }

        public void Unregister(KnifeCombatController knife)
        {
            if (knife == null) return;
            knives.Remove(knife);
        }

        public void RepairAll()
        {
            foreach (var k in knives)
            {
                if (k != null)
                    k.RepairToMax();
            }

            Debug.Log($"[KnifeRepairSystem] Repaired all knives. Count={knives.Count}");
        }
    }
}
