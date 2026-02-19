using UnityEngine;
using TMPro;

namespace CosmereHunt.Disguise
{
    public class ForensicsUI : MonoBehaviour
    {
        public TMP_Text text;
        public float autoHideSeconds = 3f;

        private float hideAt;

        private void Awake()
        {
            if (text != null)
                text.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (text == null) return;

            if (text.gameObject.activeSelf && Time.time >= hideAt)
                text.gameObject.SetActive(false);
        }

        public void Show(string msg)
        {
            if (text == null) return;

            text.text = msg;
            text.gameObject.SetActive(true);
            hideAt = Time.time + autoHideSeconds;
        }
    }
}
