using UnityEngine;

public class LevelState : MonoBehaviour
{
    [SerializeField] private GameObject _oldObjective;
    [SerializeField] private GameObject _newObjective;
    [SerializeField] private bool _hasReadObelisk;

    // Update is called once per frame
    void Update()
    {
        if (GameStateSript.HasReadObelisk)
        {
            _oldObjective.SetActive(false);
            _newObjective.SetActive(true);
        }
        else
        {
            _oldObjective.SetActive(true);
            _newObjective.SetActive(false);
        }
    }
}
