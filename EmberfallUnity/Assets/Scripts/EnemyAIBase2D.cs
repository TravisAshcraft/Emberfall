using UnityEngine;

namespace Emberfall.Core
{
    [RequireComponent(typeof(Health2D))]
    public abstract class EnemyAIBase2D : MonoBehaviour
    {
        [SerializeField] protected float detectionRange = 8f;
        [SerializeField] protected float attackRange = 1.2f;
        [SerializeField] protected float moveSpeed = 3f;
        [SerializeField] protected float attackCooldown = 1f;

        protected Transform Target;

        private Rigidbody2D _rb;
        private Health2D _health;
        private float _nextAttackTime;
        private bool _dead;
        private Vector2 _desiredVelocity;

        protected bool IsAttackLocked { get; private set; }

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<Health2D>();
            if (_health != null)
            {
                _health.OnDied += HandleDied;
            }

            if (_rb != null)
            {
                _rb.freezeRotation = true;
                _rb.gravityScale = 0f;
            }
        }

        protected virtual void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnDied -= HandleDied;
            }
        }

        protected virtual void Update()
        {
            if (_dead)
            {
                return;
            }

            if (Target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    Target = player.transform;
                }

                SetDesiredVelocity(Vector2.zero);
                return;
            }

            if (IsAttackLocked)
            {
                SetDesiredVelocity(Vector2.zero);
                return;
            }

            Vector2 toTarget = (Vector2)(Target.position - transform.position);
            float distance = toTarget.magnitude;

            if (distance > detectionRange)
            {
                SetDesiredVelocity(Vector2.zero);
                return;
            }

            if (distance > attackRange)
            {
                SetDesiredVelocity(toTarget.normalized * moveSpeed);
                return;
            }

            SetDesiredVelocity(Vector2.zero);
            if (Time.time >= _nextAttackTime)
            {
                _nextAttackTime = Time.time + attackCooldown;
                ExecuteAttack();
            }
        }

        protected virtual void FixedUpdate()
        {
            if (_dead)
            {
                return;
            }

            if (_rb != null)
            {
                _rb.linearVelocity = _desiredVelocity;
            }
            else
            {
                transform.position += (Vector3)(_desiredVelocity * Time.fixedDeltaTime);
            }
        }

        public virtual void SetTarget(Transform target)
        {
            Target = target;
        }

        public virtual void OnDeath()
        {
            if (_dead)
            {
                return;
            }

            _dead = true;
            SetDesiredVelocity(Vector2.zero);

            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = false;
            }

            RoomController2D room = GetComponentInParent<RoomController2D>();
            if (room != null)
            {
                room.RegisterEnemyDeath();
            }

            enabled = false;
        }

        protected void SetAttackLock(bool isLocked)
        {
            IsAttackLocked = isLocked;
            if (isLocked)
            {
                SetDesiredVelocity(Vector2.zero);
            }
        }

        protected void SetDesiredVelocity(Vector2 velocity)
        {
            _desiredVelocity = velocity;
        }

        protected Vector2 GetDirectionToTargetOrRight()
        {
            if (Target == null)
            {
                return Vector2.right;
            }

            Vector2 dir = ((Vector2)(Target.position - transform.position)).normalized;
            return dir.sqrMagnitude > 0.001f ? dir : Vector2.right;
        }

        private void HandleDied(Health2D _)
        {
            OnDeath();
        }

        protected abstract void ExecuteAttack();
    }
}
