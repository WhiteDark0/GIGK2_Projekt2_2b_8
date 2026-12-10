using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _lookAction;
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private Transform _camera;
    [SerializeField] private float _moveSpeed = 4f;
    [SerializeField] private float _jumpHeight = 1f;
    [SerializeField] private float _mouseSensitivity = 0.1f; // degrees per pixel
    [SerializeField] private float _stickSensitivity = 150f; // degrees per second

    private CharacterController _controller;
    private float _pitch;
    private float _verticalVelocity;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
        _lookAction.action.Enable();
        _jumpAction.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
        _lookAction.action.Disable();
        _jumpAction.action.Disable();
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Mathf.Approximately(Time.timeScale, 0f))
            return;

        Look();
        Move();
    }

    private void Look()
    {
        bool isMouse = _lookAction.action.activeControl?.device is Pointer;
        float sensitivity = isMouse ? _mouseSensitivity : _stickSensitivity * Time.deltaTime;
        Vector2 look = _lookAction.action.ReadValue<Vector2>() * sensitivity;

        _pitch = Mathf.Clamp(_pitch - look.y, -85f, 85f);
        _camera.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        transform.Rotate(0f, look.x, 0f);
    }

    private void Move()
    {
        Vector2 input = Vector2.ClampMagnitude(_moveAction.action.ReadValue<Vector2>(), 1f);
        Vector3 velocity = (transform.right * input.x + transform.forward * input.y) * _moveSpeed;

        if (!_controller.isGrounded)
            _verticalVelocity += Physics.gravity.y * Time.deltaTime;
        else if (_jumpAction.action.WasPressedThisFrame())
            _verticalVelocity = Mathf.Sqrt(-2f * Physics.gravity.y * _jumpHeight);
        else
            _verticalVelocity = -2f;
        velocity.y = _verticalVelocity;

        CollisionFlags collision = _controller.Move(velocity * Time.deltaTime);
        if ((collision & CollisionFlags.Above) != 0)
            _verticalVelocity = Mathf.Min(_verticalVelocity, 0f);
    }
}
