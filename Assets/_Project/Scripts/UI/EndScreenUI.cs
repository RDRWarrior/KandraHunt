using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreenUI : MonoBehaviour
{
    [Header("Refs")]
    public CanvasGroup group;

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
        Debug.Log($"[EndScreenUI] ShowWin on {name}. (before) alpha={group.alpha} interactable={group.interactable}");

        group.alpha = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log($"[EndScreenUI] (after) alpha={group.alpha} interactable={group.interactable}");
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
        SceneManager.LoadScene("MainMenu");
    }
}
