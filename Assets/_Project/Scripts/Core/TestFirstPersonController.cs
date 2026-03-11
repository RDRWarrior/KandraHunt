using UnityEngine;
using UnityInput = UnityEngine.Input;

namespace CosmereHunt.Core
{
    [RequireComponent(typeof(CharacterController))]
    public class TestFirstPersonController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float gravity = -25f;

        [Header("Look")]
        public Transform cameraPivot; // assign a child CameraPivot
        public float mouseSensitivity = 2f;
        public float pitchMin = -80f;
        public float pitchMax = 80f;

        private CharacterController cc;
        private float verticalVel;
        private float yaw;
        private float pitch;

        private void Awake()
        {
            cc = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void Update()
        {
            // If pause menu is open, do not process FPS input
            if (CosmereHunt.UI.PauseMenuController.IsPaused)
                return;

            // Unlock cursor for debugging
            if (UnityInput.GetKeyDown(KeyCode.Escape))
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            Look();
            Move();
        }

        private void Look()
        {
            float mx = UnityInput.GetAxisRaw("Mouse X") * mouseSensitivity;
            float my = UnityInput.GetAxisRaw("Mouse Y") * mouseSensitivity;

            yaw += mx;
            pitch -= my;
            pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);

            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            if (cameraPivot != null)
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Move()
        {
            float h = UnityInput.GetAxisRaw("Horizontal");
            float v = UnityInput.GetAxisRaw("Vertical");

            Vector3 move = (transform.right * h + transform.forward * v);
            move = Vector3.ClampMagnitude(move, 1f) * moveSpeed;

            if (cc.isGrounded && verticalVel < 0f)
                verticalVel = -2f;

            verticalVel += gravity * Time.deltaTime;

            Vector3 velocity = move + Vector3.up * verticalVel;
            cc.Move(velocity * Time.deltaTime);
        }
    }
}