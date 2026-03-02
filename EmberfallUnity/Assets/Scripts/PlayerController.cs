using UnityEngine;

namespace Emberfall.Core
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private CombatController combatController;

        private Vector2 _moveInput;
        private Vector3 _lastMoveDirection = Vector3.forward;

        public Vector2 MoveInput => _moveInput;
        public Vector3 LastMoveDirection => _lastMoveDirection;

        private void Awake()
        {
            if (combatController == null)
            {
                combatController = GetComponent<CombatController>();
            }
        }

        private void Update()
        {
            ReadInput();
            Move();
            ReadCombatInput();
        }

        private void ReadInput()
        {
            _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

            if (_moveInput.sqrMagnitude > 0.001f)
            {
                _lastMoveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
            }
        }

        private void Move()
        {
            Vector3 delta = new Vector3(_moveInput.x, 0f, _moveInput.y) * (moveSpeed * Time.deltaTime);
            transform.position += delta;

            if (_lastMoveDirection.sqrMagnitude > 0.001f)
            {
                transform.forward = Vector3.Lerp(transform.forward, _lastMoveDirection, 15f * Time.deltaTime);
            }
        }

        private void ReadCombatInput()
        {
            if (combatController == null)
            {
                return;
            }

            if (Input.GetButtonDown("Fire1"))
            {
                combatController.TryAttack();
            }
        }
    }
}
