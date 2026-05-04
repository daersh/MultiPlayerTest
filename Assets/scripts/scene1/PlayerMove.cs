using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace scene1
{
    public class PlayerMove : MonoBehaviour
    {
        public float moveSpeed = 5.0f;
        public float jumpPower = 5.0f;
        private Vector3 _pos;
        private InputAction _action;
        private InputAction _jumpAction;
        private Rigidbody _rb; // 현재 객체에 대한 rigid body 불러와버리기ㅣㅣㅣ
        private Camera _cam;
        private bool _isGround;
        
        
        private void Awake()
        {
            _action = new InputAction("Move");
            _action.AddCompositeBinding("Dpad")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            _jumpAction = new InputAction("Jump", binding: "<Keyboard>/space");
            
        }

        private void OnEnable()
        {
            _action.Enable();
            _jumpAction.Enable();
        }

        private void OnDisable()
        {
            _action.Disable();
            _jumpAction.Disable();
        }
        void Start()
        {
            _pos = transform.position;
            _rb = GetComponent<Rigidbody>();
            _cam = Camera.main;
        }

        void Update()
        {
            if(CheckIsUI())return;
            MovePlayer();
            CheckJump();
            SendMovePacket();
        }

        private bool CheckIsUI()
        {
            if (!EventSystem.current || !EventSystem.current.currentSelectedGameObject) return false;
            var selectedObj = EventSystem.current.currentSelectedGameObject;
            return selectedObj.GetComponent<UnityEngine.UI.InputField>() || 
                   selectedObj.GetComponent<TMP_InputField>();
        }

        private void MovePlayer()
        {

            var inputDir = _action.ReadValue<Vector2>();
            if(inputDir == Vector2.zero) return;
            
            var camForward = _cam.transform.forward;
            var camRight = _cam.transform.right;
            
            camForward.y = 0;
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();
            var moveDirection = (camForward * inputDir.y + camRight * inputDir.x).normalized;
            
            transform.position += Time.deltaTime * moveSpeed * moveDirection;
            if (moveDirection != Vector3.zero)
            {
                var targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 0.15f);
            }
        }
        private void CheckJump()
        {
            if (_jumpAction.triggered && _rb && _isGround) 
                _rb.AddForce(Vector3.up * jumpPower, ForceMode.Impulse);
        }

        private void SendMovePacket()
        {
            if (!(Vector3.Distance(_pos, transform.position) > 0.1f)) return;
        
            _pos = transform.position;
            if (WebSocketManager.Instance)
            {
                WebSocketManager.Instance.SendMovePacket(transform.position);
            }
        }

        private void OnCollisionStay(Collision other)
        {
            if(other.gameObject.CompareTag("Ground")) _isGround = true;
        }

        private void OnCollisionExit(Collision other)
        {
            if (other.gameObject.CompareTag("Ground")) _isGround = false;
        }
    }
}
