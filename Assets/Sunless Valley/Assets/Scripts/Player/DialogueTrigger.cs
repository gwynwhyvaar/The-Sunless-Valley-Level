using Unity.Cinemachine;

using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] GameObject _dialogInput;
    [SerializeField] GameObject _dialogImage;
    [SerializeField] CinemachineCamera _dialogueCamera;
    [SerializeField] string _tag;

    private bool _isDialogImageEnabled;
    private bool _isInDialog;
    [SerializeField] private Collider _otherCollider;

    void Awake()
    {
        Debug.Assert(_dialogImage != null, "Dialog Image is missing!", this);

        _dialogImage?.SetActive(false);
        _dialogInput?.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"other tag: {other.tag}");
        if (other.CompareTag(_tag))
        {
            Debug.Log("showing dialog");
            ShowDialogPopup();
            _otherCollider = other;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(_tag))
        {
            TurnOffDialogPopup();
            _otherCollider = null;
        }
    }

    /// <summary>
    /// enables the dialogue popup and input system for the dialog
    /// </summary>
    void ShowDialogPopup()
    {
        _dialogImage?.SetActive(true);
        _dialogInput?.SetActive(true);

        _isDialogImageEnabled = true;
    }

    /// <summary>
    /// disables the dialogue pop-up and input system for the dialog
    /// </summary>
    void TurnOffDialogPopup()
    {
        _dialogImage?.SetActive(false);
        _dialogInput?.SetActive(false);

        _isDialogImageEnabled = false;
    }

    /// <summary>
    /// Mapped to the speech input key: enables the dialogue camera, while disabling player movement input
    /// </summary>
    /// <param name="callbackContext"></param>
    public void EnableSpeechDialogCamera(InputAction.CallbackContext callbackContext)
    {
        if (_otherCollider == null)
        {
            return;
        }
        if (_isInDialog)
        {
            return;
        }
        if (!callbackContext.performed || !_dialogInput.activeSelf || _dialogueCamera == null)
        {
            return;
        }
        PlayerController.Instance.DisableInput();
        _dialogueCamera.Priority = GameEntitiesConstants.MainCameraPriority;
        if (_otherCollider.TryGetComponent(out NpcDialogueStarter dialogueStarter))
        {
            dialogueStarter.StartConversation();
        }
    }

    /// <summary>
    /// reverts the camera back to the normal perspective
    /// </summary>
    public void DisableSpeechDialogCamera()
    {
        if (_dialogueCamera != null)
        {
            _dialogueCamera.Priority = GameEntitiesConstants.LowPriority;
            _isInDialog = false;
            PlayerController.Instance.EnableInput();
        }
    }
}
