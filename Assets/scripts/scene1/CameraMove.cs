using UnityEngine;
using UnityEngine.InputSystem;

namespace scene1
{
    public class CameraMove : MonoBehaviour
    {
        public GameObject player;
        public float distance = 10f; // 플레이어와 카메라 사이의 거리
        private float rotationSpeed = 0.2f; // 마우스로 드래그할 때 돌아가는 속도

        private float _yaw = 0f;    // 좌우 회전 각도 (Y축)
        private float _pitch = 20f; // 상하 회전 각도 (X축)
    
        
        void LateUpdate()
        {
            if (!player) return;

            if (Mouse.current != null)
            {
                if (Mouse.current.leftButton.isPressed)
                {
                    var mouseDelta = Mouse.current.delta.ReadValue();

                    _yaw += mouseDelta.x * rotationSpeed;
                    _pitch -= mouseDelta.y * rotationSpeed;
                    _pitch = Mathf.Clamp(_pitch, -10f, 60f);
                }
            }

            var rotation = Quaternion.Euler(_pitch, _yaw, 0);
            var newOffset = rotation * new Vector3(0, 0, -distance);
            transform.position = player.transform.position + newOffset;
            transform.LookAt(player.transform.position + Vector3.up * 1.5f);
        }
    }
}
