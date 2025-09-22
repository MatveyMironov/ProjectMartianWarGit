using UnityEngine;

namespace CameraFollower
{
    public class TargetLooker_MB : MonoBehaviour
    {
        [SerializeField] private Transform target;

        private void Update()
        {
            Vector3 lookDirection = (target.position - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        }
    }
}