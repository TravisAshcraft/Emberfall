using UnityEngine;

namespace Emberfall.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;

        [Header("Dash")]
        [SerializeField] private float dashDistance = 3.5f;
        [SerializeField] private float dashDuration = 0.14f;
        [SerializeField] private float dashCooldown = 1.2f;
        [SerializeField] private float iFrameDuration = 0.2f;
        [SerializeField] private KeyCode dashKey = KeyCode.Space;

        [SerializeField] private CombatController2D combatController;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private Vector2 _lastMoveDirection = Vector2.right;

        private float _dashRemaining;
        private float _dashCooldownRemaining;
        private float _iFrameRemaining;
        private Vector2 _dashDirection;
        private float _dashSpeed;

        public Vector2 MoveInput => _moveInput;
        public Vector2 LastMoveDirection => _lastMoveDirection;
        public bool IsDashing => _dashRemaining > 0f;
        public bool IsInvulnerable => _iFrameRemaining > 0f;
        public float DashCooldownRemaining => Mathf.Max(0f, _dashCooldownRemaining);

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (combatController == null)
            {
                combatController = GetComponent<CombatController2D>();
            }

            _dashSpeed = Mathf.Max(0.01f, dashDistance / Mathf.Max(0.01f, dashDuration));
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _dashCooldownRemaining = Mathf.Max(0f, _dashCooldownRemaining - dt);
            _iFrameRemaining = Mathf.Max(0f, _iFrameRemaining - dt);

            if (_dashRemaining > 0f)
            {
                _dashRemaining = Mathf.Max(0f, _dashRemaining - dt);
            }

            _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            if (_moveInput.sqrMagnitude > 0.001f)
            {
                _lastMoveDirection = _moveInput;
            }

            if (Input.GetKeyDown(dashKey))
            {
                TryDash();
            }

            if (combatController != null && Input.GetButtonDown("Fire1"))
            {
                combatController.TryAttack(_lastMoveDirection);
            }
        }

        private void FixedUpdate()
        {
            if (_rb == null)
            {
                return;
            }

            if (_dashRemaining > 0f)
            {
                _rb.linearVelocity = _dashDirection * _dashSpeed;
                return;
            }

            _rb.linearVelocity = _moveInput * moveSpeed;
        }

        private void TryDash()
        {
            if (_dashRemaining > 0f || _dashCooldownRemaining > 0f)
            {
                return;
            }

            Vector2 dashDir = _moveInput.sqrMagnitude > 0.001f ? _moveInput : _lastMoveDirection;
            if (dashDir.sqrMagnitude <= 0.001f)
            {
                dashDir = Vector2.right;
            }

            _dashDirection = dashDir.normalized;
            _dashRemaining = Mathf.Max(0.01f, dashDuration);
            _dashCooldownRemaining = Mathf.Max(0.01f, dashCooldown);
            _iFrameRemaining = Mathf.Max(0f, iFrameDuration);
        }
    }
}
