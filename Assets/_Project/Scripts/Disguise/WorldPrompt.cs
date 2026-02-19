using UnityEngine;
using TMPro;

namespace CosmereHunt.UI
{
    public class WorldPrompt : MonoBehaviour
    {
        [Header("Refs")]
        public GameObject root;      // parent for prompt visuals (optional)
        public TMP_Text text;        // the TMP text

        [Header("Billboard")]
        public bool faceCamera = true;

        [Header("Offset")]
        public Vector3 worldOffset = new Vector3(0f, 1.2f, 0f);

        private Transform cam;

        private void Awake()
        {
            if (root == null) root = gameObject;
            cam = Camera.main != null ? Camera.main.transform : null;
            Hide();
        }

        private void LateUpdate()
        {
            if (!faceCamera) return;
            if (cam == null && Camera.main != null) cam = Camera.main.transform;
            if (cam == null) return;

            // Face the camera
            transform.rotation = Quaternion.LookRotation(transform.position - cam.position);
        }

        public void SetText(string msg)
        {
            if (text != null) text.text = msg;
        }

        public void Show(string msg)
        {
            SetText(msg);
            if (root != null) root.SetActive(true);
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
        }

        public void SnapAbove(Transform target)
        {
            if (target == null) return;
            transform.position = target.position + worldOffset;
        }
    }
}
