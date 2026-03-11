using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace CosmereHunt.UI
{
    public class GameSettingsController : MonoBehaviour
    {
        [Header("UI")]
        public Slider masterVolumeSlider;
        public Slider mouseSensitivitySlider;
        public Slider brightnessSlider;
        public Image brightnessDarkOverlay;
        public Image brightnessLightOverlay;

        private const string MasterVolumeKey = "MasterVolume";
        private const string MouseSensitivityKey = "MouseSensitivity";
        private const string BrightnessKey = "Brightness";

        public TMP_Text masterVolumeValueText;
        public TMP_Text mouseSensitivityValueText;
        public TMP_Text brightnessValueText;

        private void Start()
        {
            float savedVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
            float savedSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(MouseSensitivityKey, 2f), 0.2f, 5f);

            if (masterVolumeValueText != null)
                masterVolumeValueText.text = Mathf.RoundToInt(masterVolumeSlider.value).ToString();

            if (mouseSensitivityValueText != null)
                mouseSensitivityValueText.text = mouseSensitivitySlider.value.ToString("0.0");

            if (brightnessValueText != null)
                brightnessValueText.text = Mathf.RoundToInt(brightnessSlider.value).ToString();

            ApplyMasterVolume(savedVolume);
            ApplyMouseSensitivity(savedSensitivity);
        }

        public void OnMasterVolumeChanged(float value)
        {
            float normalized = Mathf.Clamp01(value / 10f);

            ApplyMasterVolume(normalized);

            if (masterVolumeValueText != null)
                masterVolumeValueText.text = Mathf.RoundToInt(value).ToString();

            PlayerPrefs.SetFloat(MasterVolumeKey, normalized);
            PlayerPrefs.Save();
        }

        public void OnMouseSensitivityChanged(float value)
        {
            float sensitivity = Mathf.Clamp(value, 0.2f, 10f);

            ApplyMouseSensitivity(sensitivity);

            if (mouseSensitivityValueText != null)
                mouseSensitivityValueText.text = sensitivity.ToString("0.0");

            PlayerPrefs.SetFloat(MouseSensitivityKey, sensitivity);
            PlayerPrefs.Save();
        }

        public void ResetMouseSensitivityPref()
        {
            PlayerPrefs.DeleteKey(MouseSensitivityKey);
            PlayerPrefs.Save();

            float defaultSensitivity = 2f;

            if (mouseSensitivitySlider != null)
                mouseSensitivitySlider.value = defaultSensitivity;

            ApplyMouseSensitivity(defaultSensitivity);

            Debug.Log("[GameSettings] Mouse sensitivity reset to default.");
        }

        private void ApplyMasterVolume(float value)
        {
            AudioListener.volume = Mathf.Clamp01(value);
        }

        private void ApplyMouseSensitivity(float value)
        {
            var localPlayer = FindObjectOfType<CosmereHunt.Core.LocalPlayerTag>();
            if (localPlayer == null)
            {
                Debug.LogWarning("[GameSettings] No LocalPlayerTag found for mouse sensitivity.");
                return;
            }

            var controller = localPlayer.GetComponentInChildren<CosmereHunt.Core.TestFirstPersonController>(true);
            if (controller == null)
            {
                Debug.LogWarning("[GameSettings] No TestFirstPersonController found on local player.");
                return;
            }

            controller.mouseSensitivity = value;
            Debug.Log($"[GameSettings] Mouse sensitivity set to {value}");
        }

        public void OnBrightnessChanged(float value)
        {
            float normalized = Mathf.Clamp01(value / 10f);

            ApplyBrightness(normalized);

            if (brightnessValueText != null)
                brightnessValueText.text = Mathf.RoundToInt(value).ToString();
        }

        private void ApplyBrightness(float value)
        {
            // value:
            // 0.0 = darkest
            // 0.5 = normal
            // 1.0 = brightest

            if (brightnessDarkOverlay != null)
            {
                Color c = brightnessDarkOverlay.color;
                c.a = (value < 0.5f) ? Mathf.Lerp(0.6f, 0f, value / 0.5f) : 0f;
                brightnessDarkOverlay.color = c;
            }

            if (brightnessLightOverlay != null)
            {
                Color c = brightnessLightOverlay.color;
                c.a = (value > 0.5f) ? Mathf.Lerp(0f, 0.25f, (value - 0.5f) / 0.5f) : 0f;
                brightnessLightOverlay.color = c;
            }
        }
    }
}