using UnityEngine;

namespace OpenWorldGame.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class SimplePlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6.5f;
        [SerializeField] private float jumpImpulse = 6.5f;
        [SerializeField] private float groundCheckDistance = 0.7f;
        [SerializeField] private LayerMask groundLayers = ~0;

        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            var h = Input.GetAxisRaw("Horizontal");
            var v = Input.GetAxisRaw("Vertical");

            var cam = Camera.main;
            var forward = Vector3.forward;
            var right = Vector3.right;
            if (cam != null)
            {
                var f = cam.transform.forward;
                f.y = 0f;
                forward = f.sqrMagnitude > 0.001f ? f.normalized : Vector3.forward;
                right = Vector3.Cross(Vector3.up, forward).normalized;
            }

            var dir = (forward * v + right * h);
            if (dir.sqrMagnitude > 1f)
            {
                dir.Normalize();
            }

            var velocity = _rb.velocity;
            velocity.x = dir.x * moveSpeed;
            velocity.z = dir.z * moveSpeed;
            _rb.velocity = velocity;

            if (dir.sqrMagnitude > 0.01f)
            {
                var targetRot = Quaternion.LookRotation(dir, Vector3.up);
                _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, targetRot, 0.18f));
            }

            if (Input.GetButton("Jump") && IsGrounded())
            {
                _rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            }
        }

        private bool IsGrounded()
        {
            var origin = transform.position + Vector3.up * 0.1f;
            return Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayers, QueryTriggerInteraction.Ignore);
        }
    }
}
