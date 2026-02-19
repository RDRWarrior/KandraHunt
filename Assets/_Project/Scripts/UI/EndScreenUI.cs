using UnityEngine;
using UnityEngine.SceneManagement;
using CosmereHunt.Core;

namespace CosmereHunt.UI
{
    public class EndScreenUI : MonoBehaviour
    {
        [Header("Refs")]
        public CanvasGroup group;

        [Header("Optional Text")]
        public TMPro.TMP_Text messageText;

        private void Reset()
        {
            group = GetComponent<CanvasGroup>();
        }

        private void Awake()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            Hide(); // start hidden, but object stays active
        }

        public void ShowWin()
        {
            ShowResult(MatchResult.KandraWin);
        }

        public void ShowResult(MatchResult result)
        {
            if (group == null)
            {
                Debug.LogError("[EndScreenUI] CanvasGroup missing.");
                return;
            }

            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;

            if (messageText != null)
            {
                messageText.text = result switch
                {
                    MatchResult.KandraWin => "Kandra Win!",
                    MatchResult.KandraLoss_Time => "Kandra Lose - Time Expired",
                    MatchResult.KandraLoss_Caught => "Kandra Lose - Caught",
                    _ => "Match Ended"
                };
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log($"[EndScreenUI] ShowResult: {result}");
        }

        public void Hide()
        {
            if (group == null) return;
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }

        public void ReturnToLobby()
        {
            // IMPORTANT: undo the global freeze
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenuV2");
        }
    }
}
