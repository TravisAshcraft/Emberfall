using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Emberfall.Core
{
    public class EnemyBrute2D : EnemyAIBase2D
    {
        [Header("Heavy Telegraph Attack")]
        [SerializeField] private int heavyDamage = 14;
        [SerializeField] private float windupSeconds = 0.45f;
        [SerializeField] private float slamRadius = 1.6f;
        [SerializeField] private float slamForwardOffset = 0.55f;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField] private SpriteRenderer telegraphRenderer;
        [SerializeField] private Color telegraphColor = new Color(1f, 0.5f, 0.5f, 1f);
        [SerializeField] private float telegraphScaleMultiplier = 1.15f;

        private bool _attackRoutineRunning;
        private readonly HashSet<Health2D> _hitThisSlam = new HashSet<Health2D>();
        private Vector3 _baseScale;
        private Color _baseColor = Color.white;
        private bool _hasRenderer;

        protected override void Awake()
        {
            base.Awake();

            _baseScale = transform.localScale;
            if (telegraphRenderer == null)
            {
                telegraphRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (telegraphRenderer != null)
            {
                _baseColor = telegraphRenderer.color;
                _hasRenderer = true;
            }
        }

        protected override void ExecuteAttack()
        {
            if (_attackRoutineRunning)
            {
                return;
            }

            StartCoroutine(HeavyAttackRoutine());
        }

        public override void OnDeath()
        {
            RestoreTelegraphVisual();
            _attackRoutineRunning = false;
            SetAttackLock(false);
            base.OnDeath();
        }

        private void OnDisable()
        {
            RestoreTelegraphVisual();
        }

        private IEnumerator HeavyAttackRoutine()
        {
            _attackRoutineRunning = true;
            SetAttackLock(true);

            float windup = Mathf.Max(0f, windupSeconds);
            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;
                float p = windup > 0.001f ? Mathf.Clamp01(t / windup) : 1f;
                ApplyTelegraphVisual(p);
                yield return null;
            }

            RestoreTelegraphVisual();
            DealHeavyHit();

            SetAttackLock(false);
            _attackRoutineRunning = false;
        }

        private void DealHeavyHit()
        {
            _hitThisSlam.Clear();

            Vector2 attackDir = GetDirectionToTargetOrRight();
            Vector2 center = (Vector2)transform.position + attackDir * slamForwardOffset;
            Collider2D[] hits = Physics2D.OverlapCircleAll(center, slamRadius, targetLayers);

            for (int i = 0; i < hits.Length; i++)
            {
                Health2D health = hits[i].GetComponentInParent<Health2D>();
                if (health == null || health.gameObject == gameObject)
                {
                    continue;
                }

                if (!_hitThisSlam.Add(health))
                {
                    continue;
                }

                health.ApplyDamage(heavyDamage, attackDir, gameObject);
            }
        }

        private void ApplyTelegraphVisual(float progress)
        {
            transform.localScale = _baseScale * Mathf.Lerp(1f, telegraphScaleMultiplier, progress);
            if (_hasRenderer)
            {
                telegraphRenderer.color = Color.Lerp(_baseColor, telegraphColor, progress);
            }
        }

        private void RestoreTelegraphVisual()
        {
            transform.localScale = _baseScale;
            if (_hasRenderer)
            {
                telegraphRenderer.color = _baseColor;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector2 attackDir = Application.isPlaying ? GetDirectionToTargetOrRight() : Vector2.right;
            Vector2 center = (Vector2)transform.position + attackDir * slamForwardOffset;
            Gizmos.color = new Color(1f, 0.35f, 0.2f, 1f);
            Gizmos.DrawWireSphere(center, slamRadius);
        }
    }
}
