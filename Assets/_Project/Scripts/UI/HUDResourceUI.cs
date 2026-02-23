using UnityEngine;
using TMPro;
using CosmereHunt.Core;

namespace CosmereHunt.UI
{
    public class HUDResourceUI : MonoBehaviour
    {
        [Header("Text Refs")]
        public TMP_Text coinText;
        public TMP_Text knifeText;
        public TMP_Text zincText;

        [Header("Display Keys")]
        public KeyCode coinKey = KeyCode.E;
        public string knifeKeyLabel = "LMB";
        public KeyCode zincKey = KeyCode.R;

        [Header("Refresh")]
        public float refreshHz = 8f;

        private float nextRefresh;
        private bool isHunter;

        private Combat.InquisitorCombatController coin;
        private Combat.KnifeCombatController knife;
        private Combat.InquisitorRevealController reveal;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isHunter = (sm != null && sm.SelectedLocalRole != null && sm.SelectedLocalRole.teamType == TeamType.Hunter);

            gameObject.SetActive(isHunter);

            if (isHunter)
                Reacquire();
        }

        private void Update()
        {
            if (!isHunter) return;

            if (coin == null || knife == null || reveal == null)
                Reacquire();

            RefreshUI();
        }

        private void Reacquire()
        {
            var local = FindObjectOfType<LocalPlayerTag>();
            if (local != null)
            {
                coin = local.GetComponentInChildren<Combat.InquisitorCombatController>(true);
                knife = local.GetComponentInChildren<Combat.KnifeCombatController>(true);
                reveal = local.GetComponentInChildren<Combat.InquisitorRevealController>(true);
            }
        }

        private void RefreshUI()
        {
            if (coinText != null)
            {
                int v = coin != null ? coin.CoinsRemaining : 0;
                coinText.text = $"[{coinKey}] Coin: {v}";
            }

            if (knifeText != null)
            {
                int v = knife != null ? knife.KnifeRemaining : 0;
                knifeText.text = $"[{knifeKeyLabel}] Knife: {v}";
            }

            if (zincText != null)
            {
                bool ready = reveal != null && reveal.HasCharge;
                zincText.text = ready
                    ? $"[{zincKey}] Zinc: READY"
                    : $"[{zincKey}] Zinc: ----";
            }
        }
    }
}