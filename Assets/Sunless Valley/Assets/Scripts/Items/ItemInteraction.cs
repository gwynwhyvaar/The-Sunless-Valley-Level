using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// script to handle interaction
/// </summary>
public class ItemInteraction : MonoBehaviour
{
    #region serialised fields
    [SerializeField] private Transform _itemSpawnPoint;
    [SerializeField] private float _degreesPerSecond = 90f;
    [SerializeField] private Transform _previousTransformLocation;
    [SerializeField] private GameObject _itemObject;
    [SerializeField] private Collider _other;
    [SerializeField] private GameObject _uiPanel;
    #endregion

    /// <summary>
    /// method to move item to spawn point
    /// </summary>
    /// <param name="callbackContext"></param>
    public void MoveItemToSpawnPoint(InputAction.CallbackContext callbackContext)
    {
        if (_other == null)
        {
            return;
        }
        if (_other != null)
        {
            _other.gameObject.transform.position = _itemSpawnPoint.transform.position;
            _other.gameObject.transform.rotation = _itemSpawnPoint.transform.rotation;
        }
        if (_uiPanel != null)
        {
            _uiPanel.SetActive(true);
        }
    }

    /// <summary>
    /// resets the item's position back to it's original position
    /// </summary>
    public void Reset()
    {
        if (_other != null && _other.CompareTag(GameEntitiesConstants.Item))
        {
            Debug.Log("resetting position ...");
            // reset the position
            // Instantiate(_itemObject, _previousTransformLocation.position, _previousTransformLocation.rotation);
            _itemObject.transform.position = _previousTransformLocation.transform.position;
            _itemObject.transform.rotation = _previousTransformLocation.transform.rotation;
            // reset the panel ui
            if (_uiPanel != null)
            {
                _uiPanel.SetActive(false);
            }
            _other = null;
        }
    }

    /// <summary>
    /// when the player collides with an item, the item's previous location is stored in a temporaty variable
    /// </summary>
    /// <param name="other"></param>
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameEntitiesConstants.Item))
        {
            var starter = (NpcDialogueStarter)other.gameObject.GetComponent<NpcDialogueStarter>() as NpcDialogueStarter;
            if (starter != null)
            {
                _previousTransformLocation = starter.GetResetSpawnPoint().transform;
            }
            _itemObject = other.gameObject;
            _other = other;
        }
    }

    /// <summary>
    /// when the player exits the collision box of an item
    /// </summary>
    /// <param name="other"></param>
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameEntitiesConstants.Item))
        {
            _previousTransformLocation = null;
            _itemObject = null;
            _other = null ;
        }
    }
    public void RotateUp(InputAction.CallbackContext callbackContext)
    {
        bool isPressed = callbackContext.ReadValueAsButton();
        if (_itemObject == null)
        {
            return;
        }
        if (isPressed)
        {
            _itemObject.gameObject.transform.Rotate(new Vector3(_degreesPerSecond, 0f, 0f) * Time.deltaTime, Space.World);
        }
    }

    public void RotateDown(InputAction.CallbackContext callbackContext)
    {
        bool isPressed = callbackContext.ReadValueAsButton();
        if (_itemObject == null)
        {
            return;
        }
        if (!isPressed)
        {
            return;
        }
        _itemObject.gameObject.transform.Rotate(new Vector3(-_degreesPerSecond, 0f, 0f) * Time.deltaTime, Space.World);
    }

    public void RotateLeft(InputAction.CallbackContext callbackContext)
    {
        bool isPressed = callbackContext.ReadValueAsButton();
        if (_itemObject == null)
        {
            return;
        }
        if (!isPressed)
        {
            return;
        }
        _itemObject.gameObject.transform.Rotate(new Vector3(0f, _degreesPerSecond, 0f) * Time.deltaTime, Space.World);
    }

    public void RotateRight(InputAction.CallbackContext callbackContext)
    {
        bool isPressed = callbackContext.ReadValueAsButton();
        if (_itemObject == null)
        {
            return;
        }
        if (!isPressed)
        {
            return;
        }
        _itemObject.gameObject.transform.Rotate(new Vector3(0f, -_degreesPerSecond, 0f) * Time.deltaTime, Space.World);
    }

    public void Rotate(InputAction.CallbackContext callbackContext)
    {
        /*if (_itemObject == null)
        {
            Debug.Log($"item is null. exiting...");
            return;
        }
        Debug.Log($"Rotating {_itemObject.name}: {callbackContext.action}");
        _input = callbackContext.ReadValue<Vector2>();
        Debug.Log($"Rotating Input: x={_input.x}, y={_input.y}");
        _direction = new Vector3(_input.x, _input.y, 0.0f);

        var targetAngle = Mathf.Atan2(_direction.x, _direction.z) * Mathf.Rad2Deg;
        var angle = Mathf.SmoothDampAngle(_itemObject.gameObject.transform.eulerAngles.y, targetAngle, ref _currentVelocity, _smoothTime);

        _itemObject.gameObject.transform.rotation = Quaternion.Euler(0.0f, angle, 0.0f);*/
    }
}
