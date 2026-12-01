using DialogueEditor;
using UnityEngine;

public class NpcDialogueStarter : MonoBehaviour
{
    [SerializeField] private GameObject _resetSpawnPoint;
    [SerializeField] private NPCConversation _npcConversation;
    public void StartConversation() => ConversationManager.Instance.StartConversation(_npcConversation);
    public GameObject GetResetSpawnPoint() => _resetSpawnPoint;
}
