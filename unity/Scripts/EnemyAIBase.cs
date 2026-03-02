using UnityEngine;

namespace Emberfall.Core
{
    public abstract class EnemyAIBase : MonoBehaviour
    {
        public enum EnemyState
        {
            Idle,
            Chase,
            Attack,
            Recover,
            Dead
        }

        [SerializeField] protected float detectionRange = 8f;
        [SerializeField] protected float attackRange = 1.5f;
        [SerializeField] protected float moveSpeed = 2.8f;
        [SerializeField] protected float attackCooldown = 0.9f;

        protected EnemyState CurrentState = EnemyState.Idle;
        protected Transform Target;

        private float _nextAttackTime;
        private Health _health;

        protected virtual void Awake()
        {
            _health = GetComponent<Health>();
            if (_health != null)
            {
                _health.OnDied += HandleHealthDied;
            }
        }

        protected virtual void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnDied -= HandleHealthDied;
            }
        }

        protected virtual void Update()
        {
            TickState();
        }

        private void HandleHealthDied(Health health)
        {
            _ = health;
            OnDeath();
        }

        public virtual void SetTarget(Transform target)
        {
            Target = target;
        }

        protected virtual void TickState()
        {
            if (CurrentState == EnemyState.Dead)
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

                CurrentState = EnemyState.Idle;
                return;
            }

            float distance = Vector3.Distance(transform.position, Target.position);

            if (distance > detectionRange)
            {
                CurrentState = EnemyState.Idle;
                return;
            }

            if (distance > attackRange)
            {
                CurrentState = EnemyState.Chase;
                ChaseTarget();
                return;
            }

            CurrentState = EnemyState.Attack;
            TryAttack();
        }

        protected virtual void ChaseTarget()
        {
            Vector3 targetPosition = Target.position;
            targetPosition.y = transform.position.y;
            Vector3 toTarget = (targetPosition - transform.position);

            if (toTarget.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            Vector3 direction = toTarget.normalized;
            transform.position += direction * (moveSpeed * Time.deltaTime);
            transform.forward = Vector3.Lerp(transform.forward, direction, 12f * Time.deltaTime);
        }

        protected virtual void TryAttack()
        {
            if (Time.time < _nextAttackTime)
            {
                return;
            }

            ExecuteAttack();
            _nextAttackTime = Time.time + attackCooldown;
            CurrentState = EnemyState.Recover;
        }

        protected abstract void ExecuteAttack();

        public virtual void OnDeath()
        {
            if (CurrentState == EnemyState.Dead)
            {
                return;
            }

            CurrentState = EnemyState.Dead;

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = false;
            }

            RoomController room = GetComponentInParent<RoomController>();
            if (room != null)
            {
                room.RegisterEnemyDeath();
            }

            enabled = false;
        }
    }
}
