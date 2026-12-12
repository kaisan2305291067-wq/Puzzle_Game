using UnityEngine;
using VaultEscape.Core;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace VaultEscape.Player
{
    /// <summary>
    /// Controls the player's cube drone with smooth physics-based movement,
    /// supporting both the New Input System and Legacy Input Manager as well as
    /// an optional virtual joystick input override.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public class PlayerController : MonoBehaviour
    {
        private const float InputDeadzoneSqr = 0.0001f;
        private const string ObstacleHitReason = "Hit an obstacle";

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6.5f;
        [SerializeField] private float acceleration = 28f;
        [SerializeField] private bool useVirtualJoystick;

        [Header("Collision & VFX")]
        [SerializeField] private string hazardTag = "Hazard";
        [SerializeField] private GameObject deathEffectPrefab;
        [SerializeField] private Renderer playerRenderer;

        private Rigidbody _rb;
        private Vector2 _moveInput;
        private Vector2 _virtualJoystickInput;
        private bool _isDead;

        /// <summary>
        /// Gets or sets whether virtual joystick input is used instead of keyboard/gamepad input.
        /// </summary>
        public bool UseVirtualJoystick
        {
            get => useVirtualJoystick;
            set => useVirtualJoystick = value;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.useGravity = false;
            _rb.constraints = RigidbodyConstraints.FreezePositionY
                            | RigidbodyConstraints.FreezeRotationX
                            | RigidbodyConstraints.FreezeRotationY
                            | RigidbodyConstraints.FreezeRotationZ;

            if (playerRenderer == null)
            {
                playerRenderer = GetComponentInChildren<Renderer>();
            }
        }

        private void Update()
        {
            if (!IsGameplayActive())
            {
                _moveInput = Vector2.zero;
                return;
            }

            _moveInput = useVirtualJoystick ? _virtualJoystickInput : ReadDirectionalInput();
            if (_moveInput.sqrMagnitude > 1f)
            {
                _moveInput.Normalize();
            }
        }

        private void FixedUpdate()
        {
            if (!IsGameplayActive())
            {
                SetLinearVelocity(Vector3.zero);
                return;
            }

            Vector3 targetVelocity = new Vector3(_moveInput.x, 0f, _moveInput.y) * moveSpeed;
            Vector3 currentVelocity = GetLinearVelocity();
            Vector3 horizontalCurrent = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
            Vector3 nextHorizontal = Vector3.MoveTowards(horizontalCurrent, targetVelocity, acceleration * Time.fixedDeltaTime);
            SetLinearVelocity(new Vector3(nextHorizontal.x, 0f, nextHorizontal.z));
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.collider != null && collision.collider.CompareTag(hazardTag))
            {
                HandleHazardImpact();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other != null && other.CompareTag(hazardTag))
            {
                HandleHazardImpact();
            }
        }

        /// <summary>
        /// Supplies normalized 2D input from an on-screen virtual joystick.
        /// </summary>
        /// <param name="input">Normalized joystick direction (X = horizontal, Y = vertical).</param>
        public void SetVirtualJoystickInput(Vector2 input)
        {
            _virtualJoystickInput = Vector2.ClampMagnitude(input, 1f);
        }

        private bool IsGameplayActive()
        {
            return !_isDead && GameManager.Instance != null && GameManager.Instance.IsPlaying;
        }

        private void HandleHazardImpact()
        {
            if (!IsGameplayActive())
            {
                return;
            }

            _isDead = true;
            SetLinearVelocity(Vector3.zero);

            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }

            if (playerRenderer != null)
            {
                playerRenderer.enabled = false;
            }

            GameManager.Instance.GameOver(ObstacleHitReason);
        }

        private static Vector2 ReadDirectionalInput()
        {
            Vector2 input = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
            }

            Gamepad gamepad = Gamepad.current;
            if (gamepad != null && input.sqrMagnitude < InputDeadzoneSqr)
            {
                input = gamepad.leftStick.ReadValue();
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            if (input.sqrMagnitude < InputDeadzoneSqr)
            {
                input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            }
#endif

            return input;
        }

        private Vector3 GetLinearVelocity()
        {
#if UNITY_6000_0_OR_NEWER
            return _rb.linearVelocity;
#else
            return _rb.velocity;
#endif
        }

        private void SetLinearVelocity(Vector3 velocity)
        {
#if UNITY_6000_0_OR_NEWER
            _rb.linearVelocity = velocity;
#else
            _rb.velocity = velocity;
#endif
        }
    }
}
