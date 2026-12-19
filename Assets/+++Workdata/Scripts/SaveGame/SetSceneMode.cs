using UnityEngine;

public class SetSceneMode : MonoBehaviour
{
    public SaveData.SceneModeLoad sceneModeLoad;
    
    private NEWTestTimeManager _timeManager;

    private void Awake()
    {
      
    }

    public void ChangeSceneMode()
    {
        PlayerPrefSaveManager.OnSceneExit?.Invoke(sceneModeLoad);
    }

    public void Transition(string scene)
    {
        _timeManager = FindAnyObjectByType<NEWTestTimeManager>();
        _timeManager.CallTransition(scene);
    }
}
