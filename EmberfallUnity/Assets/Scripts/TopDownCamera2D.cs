using UnityEngine;

namespace Emberfall.Core
{
    public class TopDownCamera2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
        [SerializeField] private float followLerp = 10f;

        public void SetTarget(Transform followTarget)
        {
            target = followTarget;
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 desired = target.position + offset;
            desired.z = offset.z;
            transform.position = Vector3.Lerp(transform.position, desired, followLerp * Time.deltaTime);
        }
    }
}
