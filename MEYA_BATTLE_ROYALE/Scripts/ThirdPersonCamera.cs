using UnityEngine;

namespace MeyaBattleRoyale
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.5f, -4f);
        [SerializeField] private float followSmoothness = 12f;
        [SerializeField] private float lookSensitivity = 2f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;

        private float yaw;
        private float pitch = 12f;

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector2 touchLook = MobileInput.Look;
            yaw += Input.GetAxis("Mouse X") * lookSensitivity + touchLook.x;
            pitch -= Input.GetAxis("Mouse Y") * lookSensitivity + touchLook.y;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPosition = target.position + rotation * offset;
            transform.position = Vector3.Lerp(transform.position, desiredPosition, followSmoothness * Time.deltaTime);
            transform.rotation = rotation;
            MobileInput.ClearLook();
        }
    }
}
