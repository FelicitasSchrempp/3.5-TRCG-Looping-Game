using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    #region Inspector
    [Header("Movement Settings")]
    [SerializeField] private float walkingSpeed = 5f;
    [SerializeField] private float acceleration = 10;
    [SerializeField] private float deceleration = 12f;

    [Header("Jump Settings")] 
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float timeToJumpApex = 0.45f;
    [SerializeField] private float timeToFall = 0.3f;
    
    [Header("Headbob Settings")] 
    [SerializeField] private float walkBobSpeed = 12;
    [SerializeField] private float walkBobAmount = 0.05f;
    
    [Header("Gravity Settings")] 
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float groundStickForce = 2f;

    [Header("Height Settings")] 
    [SerializeField] private float standingHeight = 1.8f;
    [SerializeField] private float cameraStandingHeight = 1.6f;
    [SerializeField] private float cameraHeightSmoothing = 10f;

    [Header("Ground Settings")] 
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundMask;
    
    [Header("Look Settings")] 
    [SerializeField] private float lookMouseHorizontalSensitivity = 1f;
    [SerializeField] private float lookMouseVerticalSensitivity = 1f;
    [SerializeField] private float lookControllerHorizontalSensitivity = 1f;
    [SerializeField] private float lookControllerVerticalSensitivity = 1f;
    
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private Vector2 minMaxRotation = new Vector2(-85, 85);
    [SerializeField] private bool invertY;

    #endregion

    #region private Variables

    private PlayerInput _playerInput;
    private CharacterController _characterController;
    private PlayerStates _playerStates;

    private float _groundCheckRadius = 0.9f;
    
    private float _currentSpeed;
    private float _verticalVelocity;
    private float _upwardGravity;
    private float _downwardGravity;
    private float _jumpVelocity;
    
    private float _xRotation;
    private float _cameraBaseHeight;
    private float _currentBobSpeed;
    private float _currentBobAmount;
    private float _headbobTimer; 
    
    private float _lookHorizontalSensitivity;
    private float _lookVerticalSensitivity;
    
    [SerializeField] private bool _isGrounded;
    private bool _dontFall;
    private bool _doTemporaryMovement = false;
    
    private Vector3 _moveVelocity;
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    
    #endregion

    #region Properties

    public bool IsGrounded => _isGrounded;
    public bool CanJump => _isGrounded;

    #endregion

    #region Unity Event Methods
    private void Awake()
    {
        //TODO: Delete in some time
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;

        _playerInput = GetComponent<PlayerInput>();
        _characterController = GetComponent<CharacterController>();
        _playerStates = GetComponent<PlayerStates>();

        CalculateJumpValues();
        
        ResetHeight();
        ResetMoveSpeed();
        ResetHeadbob();
        
        ResetToBaseHeight();
    }

    private void OnEnable()
    {
        _playerStates.OnStateChange += OnStateChanged; 
        InputDeviceTracker.DeviceTypeChanged += SetSensitivityValues;
    }

    private void Start()
    { 
        SetSensitivityValues(InputDeviceType.KeyboardMouse);
    }

    private void Update()
    {
        ReadInputs();
        
        HandleLook();

        CheckGround();
        HandleMovement();

        if (_doTemporaryMovement)
        {
            HandleTemporaryMovement();
        }
        
        HandleGravity();
        
        ApplyMovement();
        
        HandleHeadbob();
    }

    private void OnDisable()
    {
        _playerStates.OnStateChange -= OnStateChanged;
      
        InputDeviceTracker.DeviceTypeChanged -= SetSensitivityValues;
    }

    #endregion
    
    #region Movement Methods

    private void ReadInputs()
    {
        _moveInput = _playerInput.MoveInput;
        _lookInput = _playerInput.LookInput;
    }

    private void HandleLook()
    {
        float mouseX = _lookInput.x * _lookHorizontalSensitivity;
        float mouseY = (invertY ? -1f : 1f) * _lookInput.y * _lookVerticalSensitivity;

        _xRotation -= mouseY;
        _xRotation = Mathf.Clamp(_xRotation, minMaxRotation.x, minMaxRotation.y);

        cameraPivot.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleMovement()
    {
        Vector3 inputDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;
        inputDirection = Vector3.ClampMagnitude(inputDirection, 1f);

        Vector3 desiredVelocity = inputDirection * _currentSpeed;
        float rate = inputDirection.sqrMagnitude > 0.01f ? acceleration : deceleration;

        _moveVelocity = Vector3.Lerp(_moveVelocity, desiredVelocity, rate * Time.deltaTime);
    }

    private void ApplyMovement()
    {
        Vector3 finalMovement = _moveVelocity;
        finalMovement.y = _verticalVelocity;
        _characterController.Move(finalMovement * Time.deltaTime);
    }

    private void CalculateJumpValues()
    {
        _jumpVelocity = 2f * jumpHeight / timeToJumpApex;
        _upwardGravity = 2f * jumpHeight / Mathf.Pow(timeToJumpApex, 2);
        //_upwardGravity = 2f * jumpHeight / (timeToJumpApex * timeToJumpApex);
        _downwardGravity = 2f * jumpHeight / Mathf.Pow(timeToFall, 2);
    }

   private void SetSensitivityValues(InputDeviceType inputDeviceType)
    {
        _lookHorizontalSensitivity = inputDeviceType == InputDeviceType.KeyboardMouse
            ? lookMouseHorizontalSensitivity
            : lookControllerHorizontalSensitivity;

        _lookVerticalSensitivity = inputDeviceType == InputDeviceType.KeyboardMouse
            ? lookMouseVerticalSensitivity
            : lookControllerVerticalSensitivity;
    }

    public void StartTemporaryMovement(float time)
    {
        StartCoroutine(MoveTemporary(time));
    }

    private void HandleTemporaryMovement()
    {
        _characterController.Move((Vector3.left * _currentSpeed) * Time.deltaTime);
    }

    private IEnumerator MoveTemporary(float time)
    {
        _doTemporaryMovement = true;
        yield return new WaitForSeconds(time);
        _doTemporaryMovement = false;
    }
    
    #endregion

    #region HeadBob

    public void SetHeadbob(float bobSpeed, float bobAmount)
    {
        _currentBobSpeed = bobSpeed;
        _currentBobAmount = bobAmount;
    }

    public void ResetHeadbob()
    {
        SetHeadbob(walkBobSpeed, walkBobAmount);
    }

    private void HandleHeadbob()
    {
        float targetY = _cameraBaseHeight;
        bool isMoving = _isGrounded && _moveInput.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            _headbobTimer += Time.deltaTime * _currentBobSpeed;

            if (_headbobTimer > Mathf.PI * 2f)
            {
                _headbobTimer -= Mathf.PI * 2f;
            }

            targetY += Mathf.Sin(_headbobTimer) * _currentBobAmount;
        }
        else
        {
            _headbobTimer = 0;
        }

        Vector3 pivotPosition = cameraPivot.localPosition;
        pivotPosition.y = Mathf.Lerp(pivotPosition.y, targetY, 1f - Mathf.Exp(-cameraHeightSmoothing * Time.deltaTime));

        cameraPivot.localPosition = pivotPosition;
    }

    #endregion
    
    #region Gravity Methods

    private void CheckGround()
    {
        float controllerRadius = _characterController.radius;
        float checkRadius = controllerRadius * _groundCheckRadius;
        Vector3 origin = transform.position + Vector3.up * controllerRadius;
        float castDistance = controllerRadius - checkRadius + groundCheckDistance;

        bool hitGround = Physics.SphereCast(origin, checkRadius, Vector3.down, out RaycastHit groundHit,
            castDistance, groundMask, QueryTriggerInteraction.Ignore);

        _isGrounded = hitGround && _verticalVelocity <= 0f;
    }
    
    private void HandleGravity()
    {
        if (_isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = -groundStickForce;
        }

        float currentGravity = _verticalVelocity > 0f ? _upwardGravity : _downwardGravity;
        _verticalVelocity -= currentGravity * Time.deltaTime;
    }
    
    public void StopGravity()
    {
        _dontFall = true;
        _verticalVelocity = 0f;
        gravity = 0f;
    }
    
    public void ResumeGravity()
    {
        _dontFall = false;
        gravity = -9.81f;
    }

    #endregion

    #region Utility Methods

    public void Jump()
    {
        _verticalVelocity = _jumpVelocity;
        _isGrounded = false;
    }
    
    public void SetMoveSpeed(float speed)
    {
        _currentSpeed = speed;
    }

    public void ResetMoveSpeed()
    {
        SetMoveSpeed(walkingSpeed);
    }

    public void SetHeight(float height, float cameraHeight)
    {
        _characterController.height = height;
        _characterController.center = new Vector3(0f, height / 2f, 0f);

        _cameraBaseHeight = cameraHeight;
    }

    public void ResetHeight()
    {
        SetHeight(standingHeight, cameraStandingHeight);
    }

    public bool CanStandUp(LayerMask ceilingMask)
    {
        float distance = standingHeight - _characterController.height;
        if (distance <= 0f) return true;

        float radius = _characterController.radius * _groundCheckRadius;
        Vector3 origin = transform.position + Vector3.up * (_characterController.height - _characterController.radius);

        return !Physics.SphereCast(origin, radius, Vector3.up, out _, distance, ceilingMask, QueryTriggerInteraction.Ignore);
    }

    private void HandleCameraHeight()
    {
        Vector3 pivotPosition = cameraPivot.localPosition;
        pivotPosition.y = Mathf.Lerp(pivotPosition.y, _cameraBaseHeight, cameraHeightSmoothing * Time.deltaTime);
        cameraPivot.localPosition = pivotPosition;
    }
    
    private void ResetToBaseHeight()
    {
        Vector3 pivotPosition = cameraPivot.localPosition;
        pivotPosition.y = _cameraBaseHeight;
        cameraPivot.localPosition = pivotPosition;
        ResetHeight();
    }

    private void OnStateChanged(MovementState oldState, MovementState newState)
    {
        if (newState == MovementState.Walking)
        {
            ResetMoveSpeed();
            ResetHeadbob();
        }
    }

    #endregion
    
    
}