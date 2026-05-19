using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private const float MIN_SPEED_MULTIPLIER = 0.1f;
    private const float GROUNDED_VERTICAL_VELOCITY = -2f;

    [Header("Movement")]
    [SerializeField] private float _walkSpeed = 3.5f;
    [SerializeField] private float _runSpeed = 6.5f;
    [SerializeField] private float _crouchSpeed = 2.0f;
    [SerializeField] private float _gravity = -20f;

    [Header("Look")]
    [SerializeField] private Transform _cameraRoot;
    [SerializeField] private float _lookSensitivity = 2f;
    [SerializeField] private float _maxLookAngle = 80f;

    [Header("Crouch")]
    [SerializeField] private float _standingHeight = 1.8f;
    [SerializeField] private float _crouchHeight = 1.1f;

    public float CurrentSpeed { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsCrouching { get; private set; }

    public event Action<float, bool> OnMovementUpdated;

    private CharacterController _characterController;
    private float _verticalVelocity;
    private float _pitch;
    private float _speedMultiplier = 1f;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _characterController.height = _standingHeight;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Cutscene)
        {
            return;
        }

        HandleLook();
        HandleMovement();
        HandleCrouch();
        OnMovementUpdated?.Invoke(CurrentSpeed, IsCrouching);
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        _speedMultiplier = Mathf.Max(MIN_SPEED_MULTIPLIER, multiplier);
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * _lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _lookSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        if (_cameraRoot == null)
        {
            return;
        }

        _pitch = Mathf.Clamp(_pitch - mouseY, -_maxLookAngle, _maxLookAngle);
        _cameraRoot.localEulerAngles = new Vector3(_pitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = (transform.right * x + transform.forward * z).normalized;

        IsRunning = Input.GetKey(KeyCode.LeftShift) && !IsCrouching && z > 0f;

        float baseSpeed = _walkSpeed;
        if (IsCrouching)
        {
            baseSpeed = _crouchSpeed;
        }
        else if (IsRunning)
        {
            baseSpeed = _runSpeed;
        }

        CurrentSpeed = move.magnitude * baseSpeed * _speedMultiplier;

        if (_characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = GROUNDED_VERTICAL_VELOCITY;
        }

        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 velocity = move * CurrentSpeed;
        velocity.y = _verticalVelocity;

        _characterController.Move(velocity * Time.deltaTime);
    }

    private void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            IsCrouching = !IsCrouching;
            _characterController.height = IsCrouching ? _crouchHeight : _standingHeight;
        }
    }
}
