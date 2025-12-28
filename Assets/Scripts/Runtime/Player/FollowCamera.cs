using UnityEngine;

namespace OpenWorldGame.Player
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [field: SerializeField] public Transform Target { get; set; }
        [SerializeField] private Vector3 offset = new Vector3(0f, 6.5f, -8.5f);
        [SerializeField] private float followSpeed = 10f;
        [SerializeField] private float rotateSpeed = 120f;
        [SerializeField] private float pitchMin = -10f;
        [SerializeField] private float pitchMax = 60f;

        private float _yaw;
        private float _pitch = 25f;

        private void LateUpdate()
        {
            if (Target == null)
            {
                return;
            }

            _yaw += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            _pitch -= Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch, pitchMin, pitchMax);

            var rot = Quaternion.Euler(_pitch, _yaw, 0f);
            var desired = Target.position + rot * offset;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSpeed * Time.deltaTime));

            transform.LookAt(Target.position + Vector3.up * 1.0f);
        }
    }
}
