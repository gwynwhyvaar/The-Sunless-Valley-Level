using UnityEngine;

public class CharacterCapsule : MonoBehaviour
{
    private CharacterController _characterController;
    private Vector2 _input;
    private Vector3 _direction;

    [SerializeField] private float _smoothTime = 0.05f;
    [SerializeField] private float _moveSpeed;

    private float _currentVelocity;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update() => Move();

    void Move()
    {
        if (_input.sqrMagnitude == 0)
        {
            return;
        }
        var targetAngle = Mathf.Atan2(_direction.x, _direction.y) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _currentVelocity, _smoothTime);

        transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);

        _characterController.Move(_direction * _moveSpeed * Time.deltaTime);
    }
}
