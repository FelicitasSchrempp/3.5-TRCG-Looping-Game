using System;
using UnityEngine;

public class PlayerPrefSaveManager : MonoBehaviour
{
    public static Action<SaveData.SceneModeLoad> OnSceneExit;
    
    public string playerPrefKey = "default";
    
    public SaveData saveData;

    public int saveSlotIndex = 0;
    
    private NEWTestTimeManager _timeManager;
    private float _currentTime;

    private SaveData.SceneModeLoad _sceneModeLoad;
    
    

    private void Start()
    {
        _timeManager = FindAnyObjectByType<NEWTestTimeManager>();
        
        if (PlayerPrefs.HasKey(playerPrefKey))
        {
            saveData = JsonManager.LoadFromPlayerPref<SaveData>(playerPrefKey);
            //LoadGame();
            return;
        }
        JsonManager.SaveToPlayerPref(playerPrefKey, saveData);
    }

    private void Update()
    {
        _currentTime = _timeManager.ReadTime;
    }

    private void OnEnable()
    {
        OnSceneExit += SetSceneMode;
    }

    private void OnDisable()
    {
        OnSceneExit -= SetSceneMode;
    }

    public void SaveGame()
    {
        saveData.sceneMode = _sceneModeLoad;
        Vector3 playerPosition = GameObject.FindAnyObjectByType<PlayerController>().transform.position;
        saveData.saveSlots[saveSlotIndex].playerPosition = playerPosition;
        saveData.saveSlots[saveSlotIndex].time = _currentTime;
        saveData.saveSlots[saveSlotIndex].lastTimeInFirstScene = _currentTime;
        
        JsonManager.SaveToPlayerPref(playerPrefKey, saveData);

        if (FindAnyObjectByType<TestPatrol>() != null)
        {
            saveData.saveSlots[saveSlotIndex].npcPosition = GameObject.FindAnyObjectByType<TestPatrol>().transform.position;
            saveData.saveSlots[saveSlotIndex].lastNpcCorner = GameObject.FindAnyObjectByType<TestPatrol>().lastCorner;
            saveData.saveSlots[saveSlotIndex].timeOfDeparture = GameObject.FindAnyObjectByType<TestPatrol>().timeOfDeparture;
        }
        
        JsonManager.SaveToPlayerPref(playerPrefKey, saveData);
        
        Debug.Log("saved game" + _currentTime);
    }

    public void LoadGame()
    { 
        GameObject.FindAnyObjectByType<PlayerController>().transform.position = saveData.saveSlots[saveSlotIndex].playerPosition;
    }

    private void SetSceneMode(SaveData.SceneModeLoad mode)
    {
        _sceneModeLoad = mode;
    }

    
    [ContextMenu("Delete All PlayerPrefs")]
    public void DeleteAllPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
    }
}
