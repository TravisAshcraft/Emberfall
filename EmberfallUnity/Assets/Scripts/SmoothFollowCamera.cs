using UnityEngine;

namespace Emberfall.Core
{
    public class SmoothFollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 11f, -9f);
        [SerializeField] private float followDamping = 8f;
        [SerializeField] private Vector2 deadzone = new Vector2(0.35f, 0.35f);
        [SerializeField] private bool clampPosition;
        [SerializeField] private Vector2 clampX = new Vector2(-20f, 20f);
        [SerializeField] private Vector2 clampZ = new Vector2(-20f, 20f);

        [Header("Optional Shake")]
        [SerializeField] private float shakeDamping = 14f;

        private Vector3 _velocity;
        private float _shakeAmount;

        public void SetTarget(Transform followTarget)
        {
            target = followTarget;
        }

        public void AddShakeImpulse(float amount)
        {
            _shakeAmount = Mathf.Clamp01(_shakeAmount + Mathf.Max(0f, amount));
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.position + offset;
            Vector3 current = transform.position;
            Vector3 delta = desired - current;

            if (Mathf.Abs(delta.x) < deadzone.x)
            {
                desired.x = current.x;
            }

            if (Mathf.Abs(delta.z) < deadzone.y)
            {
                desired.z = current.z;
            }

            Vector3 next = Vector3.SmoothDamp(current, desired, ref _velocity, 1f / Mathf.Max(0.01f, followDamping));

            if (clampPosition)
            {
                next.x = Mathf.Clamp(next.x, clampX.x, clampX.y);
                next.z = Mathf.Clamp(next.z, clampZ.x, clampZ.y);
            }

            if (_shakeAmount > 0.0001f)
            {
                Vector2 noise = Random.insideUnitCircle * _shakeAmount * 0.22f;
                next += new Vector3(noise.x, noise.y * 0.6f, 0f);
                _shakeAmount = Mathf.Lerp(_shakeAmount, 0f, shakeDamping * Time.deltaTime);
            }

            transform.position = next;
        }
    }
}
