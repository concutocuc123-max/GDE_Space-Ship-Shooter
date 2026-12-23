using Lab02;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab03
{
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerMover : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 7f;
        [SerializeField] private float _groundAcceleration = 45f;
        [SerializeField] private float _airAcceleration = 20f;
        [SerializeField] private float _slipperyAcceleration = 12f;
        [SerializeField] private float _normalStopDeceleration = 35f;
        [SerializeField] private float _facingRightYaw = 0f;

        [Header("Jump")]
        [SerializeField] private float _jumpHeight = 3.2f;
        [SerializeField] private float _jumpCooldown = 0.15f;
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private float _groundCheckRadius = 0.28f;
        [SerializeField] private LayerMask _cloudMask;
        [SerializeField] private AudioClip _jumpClip;

        private Rigidbody _body;
        private float _moveInput;
        private float _jumpCooldownTimer;
        private int _facingDirection = 1;
        private bool _hasJumpQueued;
        private bool _isGrounded;
        private bool _isOnSlippery;
        private bool _isMovementLocked;

        public bool IsGrounded => _isGrounded;
        public bool IsOnSlippery => _isOnSlippery;
        public int FacingDirection => _facingDirection;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
            ApplyFacingRotation();
        }

        private void Update()
        {
            if (_isMovementLocked)
            {
                _moveInput = 0f;
                return;
            }

            if (_jumpCooldownTimer > 0f)
            {
                _jumpCooldownTimer -= Time.deltaTime;
            }

            ReadInput();
            UpdateFacing();
        }

        private void FixedUpdate()
        {
            UpdateGroundedState();

            if (_isMovementLocked) return;

            ApplyHorizontalMovement();
            TryExecuteJump();
        }

        private void ReadInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            float input = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
            _moveInput = input;

            bool isJumpPressed = keyboard.spaceKey.wasPressedThisFrame
                || keyboard.wKey.wasPressedThisFrame
                || keyboard.upArrowKey.wasPressedThisFrame;

            if (isJumpPressed && _isGrounded && _jumpCooldownTimer <= 0f)
            {
                _hasJumpQueued = true;
            }
        }

        private void UpdateFacing()
        {
            if (Mathf.Abs(_moveInput) < 0.01f) return;

            _facingDirection = _moveInput > 0f ? 1 : -1;
            ApplyFacingRotation();
        }

        private void ApplyFacingRotation()
        {
            float yaw = _facingDirection > 0 ? _facingRightYaw : _facingRightYaw + 180f;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void UpdateGroundedState()
        {
            if (_groundCheck == null)
            {
                _isGrounded = false;
                return;
            }

            _isGrounded = Physics.CheckSphere(
                _groundCheck.position,
                _groundCheckRadius,
                _cloudMask,
                QueryTriggerInteraction.Ignore
            );

            if (!_isGrounded)
            {
                _isOnSlippery = false;
            }
        }

        private void ApplyHorizontalMovement()
        {
            float currentVelX = _body.linearVelocity.x;

            if (Mathf.Abs(_moveInput) > 0.01f)
            {
                float targetVelX = _moveInput * _moveSpeed;
                float accel = !_isGrounded
                    ? _airAcceleration
                    : (_isOnSlippery ? _slipperyAcceleration : _groundAcceleration);

                float forceX = (targetVelX - currentVelX) * accel;
                _body.AddForce(Vector3.right * forceX, ForceMode.Acceleration);
            }
            else if (_isGrounded && !_isOnSlippery)
            {
                float brakeForceX = -currentVelX * _normalStopDeceleration;
                _body.AddForce(Vector3.right * brakeForceX, ForceMode.Acceleration);
            }
        }

        private void TryExecuteJump()
        {
            if (!_hasJumpQueued) return;
            _hasJumpQueued = false;

            if (!_isGrounded || _jumpCooldownTimer > 0f) return;

            float jumpSpeed = Mathf.Sqrt(-2f * Physics.gravity.y * _jumpHeight);

            Vector3 velocity = _body.linearVelocity;
            velocity.y = 0f;
            _body.linearVelocity = velocity;

            _body.AddForce(Vector3.up * (_body.mass * jumpSpeed), ForceMode.Impulse);
            _jumpCooldownTimer = _jumpCooldown;
            _isGrounded = false;
            _isOnSlippery = false;

            if (_jumpClip != null)
            {
                AudioManager.Instance?.PlaySfx(_jumpClip, 0.8f);
            }
        }

        public void SetOnSlippery(bool isSlippery)
        {
            _isOnSlippery = isSlippery;
        }

        public void SetMovementLocked(bool isLocked)
        {
            _isMovementLocked = isLocked;
            if (isLocked && _body != null)
            {
                _body.linearVelocity = Vector3.zero;
            }
        }

        public void TeleportTo(Vector3 targetPosition)
        {
            targetPosition.z = transform.position.z;
            _body.linearVelocity = Vector3.zero;
            _body.angularVelocity = Vector3.zero;
            _body.position = targetPosition;
            transform.position = targetPosition;
            _isOnSlippery = false;
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck == null) return;
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_groundCheck.position, _groundCheckRadius);
        }
    }
}