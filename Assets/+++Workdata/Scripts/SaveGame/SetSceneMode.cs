using UnityEngine;

public class SetSceneMode : MonoBehaviour
{
    public SaveData.SceneModeLoad sceneModeLoad;

    public void ChangeSceneMode()
    {
        PlayerPrefSaveManager.OnSceneExit?.Invoke(sceneModeLoad);
    }
}
