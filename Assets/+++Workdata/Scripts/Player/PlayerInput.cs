using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
   #region Action Events
  
  public event Action<bool> OnCrouchChanged;
  public event Action<bool> OnSprintChanged;
  public event Action OnJumpPressed;
  public event Action OnInteractPressed;
  
  #endregion
  
  private InputSystem_Actions _inputActions;
  
  private InputAction _moveAction;
  private InputAction _lookAction;
  private InputAction _interactAction;
  private InputAction _crouchAction;
  private InputAction _sprintAction;
  private InputAction _jumpAction;
  
  private InputAction _pauseAction;
  
  private Vector2 _moveInput;
  
  public bool inputEnabledOnStart = true;
  public Vector2 MoveInput => _moveInput;
  
  public Vector2 LookInput => _lookAction.ReadValue<Vector2>();


  #region Unity Events
  
  private void Awake()
  {
    _inputActions = new InputSystem_Actions();
    
    _moveAction = _inputActions.Player.Move;
    _lookAction = _inputActions.Player.Look;
    _interactAction = _inputActions.Player.Interact;
    _crouchAction = _inputActions.Player.Crouch;
    _sprintAction = _inputActions.Player.Sprint;
    _jumpAction = _inputActions.Player.Jump;
    
    _pauseAction = _inputActions.UI.Pause;
    
    if (!inputEnabledOnStart)
    {
      DisableInputs();
    }
  }

  private void Start()
  {
   
  }

  private void OnEnable()
  {
    SubscribeInputs();
   // EnableInputs();
  }

  private void OnDisable()
  {
    UnSubscribeInputs();
    DisableInputs();
  }

  private void OnDestroy()
  {
    _inputActions.Dispose();
  }
  
  #endregion
  
  
  #region Input Methods

  private void SubscribeInputs()
  {
    _moveAction.performed += Move;
    _moveAction.canceled += Move;
    
    _interactAction.started += InteractStarted;
    _interactAction.performed += InteractPerformed;
    _interactAction.canceled += InteractCanceled;
    
    _crouchAction.performed += Crouch;
    _crouchAction.canceled += Crouch;
    
    _sprintAction.performed += Sprint;
    _sprintAction.canceled += Sprint;
    
    _jumpAction.performed += Jump;
    
    _pauseAction.performed += Pause;
  }
  
  private void UnSubscribeInputs()
  {
    _moveAction.performed -= Move;
    _moveAction.canceled -= Move;
    
    _interactAction.started -= InteractStarted;
    _interactAction.performed -= InteractPerformed;
    _interactAction.canceled -= InteractCanceled;
    
     
    _crouchAction.performed -= Crouch;
    _crouchAction.canceled -= Crouch;
    
    _sprintAction.performed -= Sprint;
    _sprintAction.canceled -= Sprint;
    
    _jumpAction.performed -= Jump;
    
    _pauseAction.performed -= Pause;
  }

  public void EnableInputs()
  {
    _inputActions.Enable();
  }
  
  public void DisableInputs()
  {
    _inputActions.Disable();
    _moveInput =  Vector2.zero;
  }
  
  #endregion
  
  
  #region Input Callbacks

  private void Move(InputAction.CallbackContext ctx)
  {
    _moveInput = ctx.ReadValue<Vector2>();
  }
  
  private void InteractStarted(InputAction.CallbackContext ctx)
  {
   OnInteractPressed?.Invoke();
  }
  
  private void InteractPerformed(InputAction.CallbackContext ctx)
  {
    
  }
  
  private void InteractCanceled(InputAction.CallbackContext ctx)
  {
    
  }

  private void Crouch(InputAction.CallbackContext ctx)
  {
    OnCrouchChanged?.Invoke(ctx.performed);
  }
  
  private void Sprint(InputAction.CallbackContext ctx)
  {
    OnSprintChanged?.Invoke(ctx.performed);
  }
  
  private void Jump(InputAction.CallbackContext ctx)
  {
    OnJumpPressed?.Invoke();
  }

  private void Pause(InputAction.CallbackContext ctx)
  {
    MenuManager.OnPause?.Invoke();
  }
  
  #endregion
}
