using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private Vector2 _input;
    private CharacterController _characterController;
    private Vector3 _direction;
    private Animator _animator;

    #region serialize fields
    [SerializeField] private float _movementSpeed;
    [SerializeField] private float _smoothTime = 0.05f;
    [SerializeField] private float _gravityMultiplier = 3.0f;
    [SerializeField] private float _jumpPower;
    [SerializeField] private float _runSpeed;
    #endregion

    #region float values
    private float _currentVelocity;
    private float _gravity = -9.81f;
    private float _velocity;
    #endregion

    #region boolean flags
    private bool _isMoving;
    private bool _isJumpPresed;
    private bool _isInDialogueWindow;
    private bool _isRunPressed;
    #endregion
    private static PlayerController _instance;
    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _instance = this;
    }
    public void Move(InputAction.CallbackContext callbackContext)
    {
        _input = callbackContext.ReadValue<Vector2>();
        _direction = new Vector3(_input.x, 0.0f, _input.y);
    }
    public void Run(InputAction.CallbackContext context)
    {
        _isRunPressed = context.ReadValueAsButton();
        Debug.Log($"Run pressed: {_isRunPressed}");
    }
    private void Update()
    {
        if (_isInDialogueWindow)
        {
            _animator.SetBool("IsMoving", false);
            return;
        }
        ApplyGravity();
        ApplyRotation();
        ApplyMovement();
        ApplyAnimation();
    }
    private void ApplyRotation()
    {
        if (_input.sqrMagnitude == 0)
        {
            return;
        }
        var targetAngle = Mathf.Atan2(_direction.x, _direction.z) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _currentVelocity, _smoothTime);

        transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);
    }
    private void ApplyMovement()
    {
        if (_isRunPressed && _isMoving)
        {
            _characterController.Move(_direction * _runSpeed * Time.deltaTime);
        }
        else
        {
            _characterController.Move(_direction * _movementSpeed * Time.deltaTime);
        }
        _isMoving = (_input.x != 0 || _input.y != 0);
    }
    private void ApplyGravity()
    {
        if (IsGrounded() && _velocity < 0.0f)
        {
            _velocity = -1.0f;
        }
        else
        {
            _velocity += _gravity * _gravityMultiplier * Time.deltaTime;
        }
        _direction.y = _velocity;
    }
    public void Jump(InputAction.CallbackContext callbackContext)
    {
       // does nothing .. for now
    }
    private bool IsGrounded() => _characterController.isGrounded;
    private void ApplyAnimation()
    {
        var isMoving = _animator.GetBool("IsMoving");
        if (_isMoving)
        {
            _animator.SetBool("IsMoving", true);
        }
        else
        {
            _animator.SetBool("IsMoving", false);
        }
        if (isMoving && _isRunPressed)
        {
            _animator.SetBool("IsRunning", true);
        }
        else
        {
            _animator.SetBool("IsRunning", false);
        }
    }
    public void EnableInput()
    {
        _isInDialogueWindow = false;
    }
    public void DisableInput()
    {
        _isInDialogueWindow = true;
    }
    public static PlayerController Instance
    {
        get
        {
            return _instance;
        }
    }
}
