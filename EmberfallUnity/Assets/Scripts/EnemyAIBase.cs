using System.Collections;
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

        [Header("Attack Telegraph")]
        [SerializeField] private float attackWindupSeconds = 0.22f;
        [SerializeField] private float telegraphScaleMultiplier = 1.1f;
        [SerializeField] private Color telegraphColor = new Color(1f, 0.55f, 0.55f, 1f);

        protected EnemyState CurrentState = EnemyState.Idle;
        protected Transform Target;

        private float _nextAttackTime;
        private bool _isAttacking;
        private Health _health;
        private Renderer[] _renderers;
        private Color[] _baseColors;
        private Vector3 _baseScale;

        protected virtual void Awake()
        {
            _health = GetComponent<Health>();
            if (_health != null)
            {
                _health.OnDied += HandleHealthDied;
            }

            _renderers = GetComponentsInChildren<Renderer>();
            _baseColors = new Color[_renderers.Length];
            for (int i = 0; i < _renderers.Length; i++)
            {
                _baseColors[i] = ReadRendererColor(_renderers[i]);
            }

            _baseScale = transform.localScale;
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
            if (CurrentState == EnemyState.Dead || _isAttacking)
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
            Vector3 toTarget = targetPosition - transform.position;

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
            if (Time.time < _nextAttackTime || _isAttacking)
            {
                return;
            }

            StartCoroutine(AttackRoutine());
        }

        private IEnumerator AttackRoutine()
        {
            _isAttacking = true;
            _nextAttackTime = Time.time + attackCooldown;

            yield return TelegraphRoutine();

            if (CurrentState != EnemyState.Dead)
            {
                ExecuteAttack();
                CurrentState = EnemyState.Recover;
            }

            _isAttacking = false;
        }

        private IEnumerator TelegraphRoutine()
        {
            float windup = Mathf.Max(0f, attackWindupSeconds);
            if (windup <= 0.001f)
            {
                yield break;
            }

            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / windup);
                ApplyTelegraphVisual(p);
                yield return null;
            }

            RestoreTelegraphVisual();
        }

        private void ApplyTelegraphVisual(float progress)
        {
            float scalePulse = Mathf.Lerp(1f, telegraphScaleMultiplier, progress);
            transform.localScale = _baseScale * scalePulse;

            for (int i = 0; i < _renderers.Length; i++)
            {
                Renderer r = _renderers[i];
                if (r == null)
                {
                    continue;
                }

                if (r.material.HasProperty("_Color"))
                {
                    Color c = Color.Lerp(_baseColors[i], telegraphColor, progress);
                    r.material.color = c;
                }
            }
        }

        private void RestoreTelegraphVisual()
        {
            transform.localScale = _baseScale;

            for (int i = 0; i < _renderers.Length; i++)
            {
                Renderer r = _renderers[i];
                if (r == null)
                {
                    continue;
                }

                if (r.material.HasProperty("_Color"))
                {
                    r.material.color = _baseColors[i];
                }
            }
        }

        private static Color ReadRendererColor(Renderer r)
        {
            if (r == null || r.sharedMaterial == null)
            {
                return Color.white;
            }

            if (r.sharedMaterial.HasProperty("_Color"))
            {
                return r.sharedMaterial.color;
            }

            return Color.white;
        }

        protected abstract void ExecuteAttack();

        public virtual void OnDeath()
        {
            if (CurrentState == EnemyState.Dead)
            {
                return;
            }

            CurrentState = EnemyState.Dead;
            StopAllCoroutines();
            RestoreTelegraphVisual();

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
