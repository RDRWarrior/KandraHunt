using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

namespace CosmereHunt.Blessings
{
    public class BlessingPickUI : MonoBehaviour
    {
        [Header("Button List")]
        public Transform buttonRoot;
        public GameObject buttonPrefab;

        [Header("Description UI (optional)")]
        public TMP_Text descriptionText;

        private BlessingController controller;

        public void Initialize(BlessingController c, BlessingSO[] blessings)
        {
            controller = c;

            // Clear description
            if (descriptionText != null)
                descriptionText.text = "";

            if (blessings == null) return;

            for (int i = 0; i < blessings.Length; i++)
            {
                if (blessings[i] != null)
                    CreateButton(blessings[i]);
            }
        }

        private void CreateButton(BlessingSO blessing)
        {
            var obj = Instantiate(buttonPrefab, buttonRoot);

            // Get all TMP texts in the prefab (including inactive)
            var texts = obj.GetComponentsInChildren<TMP_Text>(true);

            // Expect: texts[0] = Title, texts[1] = Description
            if (texts != null && texts.Length > 0 && texts[0] != null)
                texts[0].text = blessing.displayName;

            if (texts != null && texts.Length > 1 && texts[1] != null)
                texts[1].text = blessing.description;

            var btn = obj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() =>
                {
                    controller.ApplyBlessing(blessing);

                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;

                    Destroy(gameObject);
                });
            }
        }


    }
}
