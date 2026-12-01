using UnityEngine;

public class PlayerDialogueDeccision: MonoBehaviour
{
    public void PlayerHasReadObelisk()
    {
        Debug.Log("Player has read the obelisk.");
        GameStateSript.HasReadObelisk = true;
    }
}
