using UnityEngine;

namespace Emberfall.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private CombatController2D combatController;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private Vector2 _lastMoveDirection = Vector2.right;

        public Vector2 MoveInput => _moveInput;
        public Vector2 LastMoveDirection => _lastMoveDirection;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            if (combatController == null)
            {
                combatController = GetComponent<CombatController2D>();
            }
        }

        private void Update()
        {
            _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
            if (_moveInput.sqrMagnitude > 0.001f)
            {
                _lastMoveDirection = _moveInput;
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

            _rb.linearVelocity = _moveInput * moveSpeed;
        }
    }
}
