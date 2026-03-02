using System.Collections;
using UnityEngine;

namespace Emberfall.Core
{
    [RequireComponent(typeof(Health))]
    public class EnemyHitFeedback : MonoBehaviour
    {
        [SerializeField] private float flashDuration = 0.08f;
        [SerializeField] private Color flashColor = new Color(1f, 0.3f, 0.3f, 1f);
        [SerializeField] private float extraKnockbackMultiplier = 1f;

        private Health _health;
        private Renderer[] _renderers;
        private Color[] _baseColors;
        private Rigidbody _rigidbody;
        private Coroutine _flashRoutine;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _rigidbody = GetComponent<Rigidbody>();
            _renderers = GetComponentsInChildren<Renderer>();
            _baseColors = new Color[_renderers.Length];

            for (int i = 0; i < _renderers.Length; i++)
            {
                _baseColors[i] = GetColor(_renderers[i]);
            }

            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
            }
        }

        private void HandleDamaged(DamageInfo damageInfo)
        {
            if (_flashRoutine != null)
            {
                StopCoroutine(_flashRoutine);
            }

            _flashRoutine = StartCoroutine(FlashRoutine());

            if (_rigidbody != null && !_rigidbody.isKinematic)
            {
                Vector3 knockDir = damageInfo.HitDirection.sqrMagnitude > 0.001f ? damageInfo.HitDirection.normalized : -transform.forward;
                float force = Mathf.Max(0f, damageInfo.KnockbackForce * extraKnockbackMultiplier);
                if (force > 0f)
                {
                    _rigidbody.AddForce(knockDir * force, ForceMode.Impulse);
                }
            }
            else
            {
                Vector3 knockDir = damageInfo.HitDirection.sqrMagnitude > 0.001f ? damageInfo.HitDirection.normalized : -transform.forward;
                transform.position += knockDir * (damageInfo.KnockbackForce * 0.03f * extraKnockbackMultiplier);
            }
        }

        private IEnumerator FlashRoutine()
        {
            ApplyColor(flashColor);
            yield return new WaitForSeconds(Mathf.Max(0.01f, flashDuration));
            RestoreColor();
            _flashRoutine = null;
        }

        private void ApplyColor(Color c)
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                Renderer r = _renderers[i];
                if (r != null && r.material.HasProperty("_Color"))
                {
                    r.material.color = c;
                }
            }
        }

        private void RestoreColor()
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                Renderer r = _renderers[i];
                if (r != null && r.material.HasProperty("_Color"))
                {
                    r.material.color = _baseColors[i];
                }
            }
        }

        private static Color GetColor(Renderer r)
        {
            if (r != null && r.sharedMaterial != null && r.sharedMaterial.HasProperty("_Color"))
            {
                return r.sharedMaterial.color;
            }

            return Color.white;
        }
    }
}
