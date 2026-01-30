using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CosmereHunt.Interaction
{
    public class InteractionUI : MonoBehaviour
    {
        [Header("UI Refs")]
        public GameObject promptRoot;      // InteractPrompt (or a parent)
        public TMP_Text promptText;        // InteractPrompt TMP component
        public GameObject barRoot;         // ProgressBG (parent)
        public Image barFill;              // ProgressFill Image

        public void ShowPrompt(string text)
        {
            if (promptText != null) promptText.text = text;
            if (promptRoot != null) promptRoot.SetActive(true);
        }

        public void HidePrompt()
        {
            if (promptRoot != null) promptRoot.SetActive(false);
        }

        public void ShowBar()
        {
            if (barRoot != null) barRoot.SetActive(true);
        }

        public void HideBar()
        {
            if (barRoot != null) barRoot.SetActive(false);
        }

        public void SetProgress01(float t01)
        {
            if (barFill != null) barFill.fillAmount = Mathf.Clamp01(t01);
        }

        public void ResetProgress()
        {
            SetProgress01(0f);
        }
    }
}
