using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.UI
{
    public class PauseMenuController : MonoBehaviour
    {
        [Header("UI Refs")]
        public GameObject panelPauseMenu;
        public GameObject panelPauseMain;
        public GameObject panelSettings;

        [Header("First Selected")]
        public GameObject firstPauseButton;
        public GameObject firstSettingsButton;

        [Header("Input")]
        public KeyCode pauseKey = KeyCode.Escape;

        public static bool IsPaused { get; private set; } = false;

        [Header("Behaviour")]
        public bool pauseWithTimeScale = false;

        private bool isOpen = false;

        private void Start()
        {
            isOpen = false;
            IsPaused = false;
            Time.timeScale = 1f;
            CloseAll();
        }

        private void Update()
        {
            if (UnityInput.GetKeyDown(pauseKey))
            {
                if (!isOpen)
                {
                    OpenPauseMenu();
                }
                else
                {
                    if (panelSettings != null && panelSettings.activeSelf)
                    {
                        BackToPauseMain();
                    }
                    else
                    {
                        ResumeGame();
                    }
                }
            }
        }

        public void OpenPauseMenu()
        {
            isOpen = true;
            IsPaused = true;

            if (panelPauseMenu != null) panelPauseMenu.SetActive(true);
            if (panelPauseMain != null) panelPauseMain.SetActive(true);
            if (panelSettings != null) panelSettings.SetActive(false);

            if (pauseWithTimeScale)
                Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            var interactor = FindObjectOfType<CosmereHunt.Interaction.PlayerInteractor>();
            if (interactor != null)
                interactor.ForceCancelInteraction();

            EventSystem.current?.SetSelectedGameObject(null);
            EventSystem.current?.SetSelectedGameObject(firstPauseButton);
        }

        public void ResumeGame()
        {
            isOpen = false;
            IsPaused = false;

            if (pauseWithTimeScale)
                Time.timeScale = 1f;

            CloseAll();

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            EventSystem.current?.SetSelectedGameObject(null);
        }

        public void OpenSettings()
        {
            if (panelPauseMain != null) panelPauseMain.SetActive(false);
            if (panelSettings != null) panelSettings.SetActive(true);

            EventSystem.current?.SetSelectedGameObject(null);
            EventSystem.current?.SetSelectedGameObject(firstSettingsButton);
        }

        public void BackToPauseMain()
        {
            if (panelPauseMain != null) panelPauseMain.SetActive(true);
            if (panelSettings != null) panelSettings.SetActive(false);

            EventSystem.current?.SetSelectedGameObject(null);
            EventSystem.current?.SetSelectedGameObject(firstPauseButton);
        }

        public void LeaveGame()
        {
            // Fully reset pause state before leaving scene
            isOpen = false;
            IsPaused = false;

            if (pauseWithTimeScale)
                Time.timeScale = 1f;
            else
                Time.timeScale = 1f; // safe anyway

            CloseAll();

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            EventSystem.current?.SetSelectedGameObject(null);

            SceneManager.LoadScene("MainMenuV2");
        }

        private void CloseAll()
        {
            if (panelPauseMenu != null) panelPauseMenu.SetActive(false);
            if (panelPauseMain != null) panelPauseMain.SetActive(false);
            if (panelSettings != null) panelSettings.SetActive(false);
        }
    }
}