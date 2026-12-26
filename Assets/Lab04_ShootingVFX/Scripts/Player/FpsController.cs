using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab04
{
    [RequireComponent(typeof(CharacterController))]
    public class FpsController : MonoBehaviour
    {
        private const float GRAVITY = -20f;

        [Header("References")]
        [SerializeField] private Transform _cameraRoot;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 6f;
        [SerializeField] private float _jumpHeight = 1.6f;

        [Header("Mouse Look")]
        [SerializeField] private float _mouseSensitivity = 0.15f;
        [SerializeField] private float _minPitch = -80f;
        [SerializeField] private float _maxPitch = 80f;

        private CharacterController _controller;
        private float _fallSpeed;
        private float _pitch;
        private bool _isControlEnabled = true;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (!_isControlEnabled) return;

            HandleLook();
            HandleMove();
        }

        public void SetControlEnabled(bool isEnabled)
        {
            _isControlEnabled = isEnabled;
        }

        private void HandleLook()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || _cameraRoot == null) return;

            Vector2 delta = mouse.delta.ReadValue();
            float yaw = delta.x * _mouseSensitivity;
            float pitchDelta = delta.y * _mouseSensitivity;

            transform.Rotate(Vector3.up * yaw);

            _pitch = Mathf.Clamp(_pitch - pitchDelta, _minPitch, _maxPitch);
            _cameraRoot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void HandleMove()
        {
            Keyboard keyboard = Keyboard.current;
            Vector2 moveInput = Vector2.zero;

            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) moveInput.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) moveInput.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) moveInput.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) moveInput.x -= 1f;
            }

            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;

            if (_controller.isGrounded && _fallSpeed < 0f)
            {
                _fallSpeed = -2f;
            }

            if (_controller.isGrounded && keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                _fallSpeed = Mathf.Sqrt(-2f * GRAVITY * _jumpHeight);
            }

            _fallSpeed += GRAVITY * Time.deltaTime;

            Vector3 velocity = moveDir * _moveSpeed + Vector3.up * _fallSpeed;
            _controller.Move(velocity * Time.deltaTime);
        }
    }
}