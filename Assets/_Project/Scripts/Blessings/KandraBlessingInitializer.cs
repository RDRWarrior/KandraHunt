using UnityEngine;
using CosmereHunt.Core;

namespace CosmereHunt.Blessings
{
    public class KandraBlessingInitializer : MonoBehaviour
    {
        public BlessingSO[] blessingPool;
        public GameObject blessingUIPrefab;

        private BlessingController controller;
        private GameObject uiInstance;

        private bool isKandra;

        private void Start()
        {
            var sm = ScenarioManager.Instance;
            isKandra =
                sm != null &&
                sm.SelectedLocalRole != null &&
                sm.SelectedLocalRole.teamType == TeamType.Hunted;

            if (!isKandra) return;

            controller = GetComponent<BlessingController>();
            if (controller == null)
            {
                Debug.LogError("[KandraBlessingInitializer] Missing BlessingController on player.");
                return;
            }

            SpawnUI();

            InquisitorEntryController.OnHuntersReleased += HandleHuntersReleased;
        }

        private void OnDestroy()
        {
            InquisitorEntryController.OnHuntersReleased -= HandleHuntersReleased;
        }

        private void SpawnUI()
        {
            if (blessingUIPrefab == null)
            {
                Debug.LogError("[KandraBlessingInitializer] blessingUIPrefab not assigned.");
                return;
            }

            // Prefer your HUD canvas specifically if present
            Canvas canvas = null;
            var canvases = FindObjectsOfType<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                if (canvases[i] != null && canvases[i].name.Contains("Canvas_HUD"))
                {
                    canvas = canvases[i];
                    break;
                }
            }
            if (canvas == null) canvas = FindObjectOfType<Canvas>(true);

            if (canvas == null)
            {
                Debug.LogError("[KandraBlessingInitializer] No Canvas found in scene.");
                return;
            }

            uiInstance = Instantiate(blessingUIPrefab, canvas.transform);

            var ui = uiInstance.GetComponent<BlessingPickUI>();
            if (ui == null)
            {
                Debug.LogError("[KandraBlessingInitializer] Blessing UI prefab missing BlessingPickUI component.");
                return;
            }

            ui.Initialize(controller, blessingPool);

            // NEW: unlock cursor while selecting
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void HandleHuntersReleased()
        {
            // NEW: if none chosen by release, auto-random
            if (controller != null && !controller.HasChosen)
                controller.ApplyRandom(blessingPool);

            // NEW: close picker if still open
            if (uiInstance != null)
                Destroy(uiInstance);

            // NEW: restore FPS cursor lock
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
