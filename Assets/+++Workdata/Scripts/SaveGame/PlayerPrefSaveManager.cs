using System;
using UnityEngine;

public class PlayerPrefSaveManager : MonoBehaviour
{
    public string playerPrefKey = "default";
    
    public SaveData saveData;

    public int saveSlotIndex = 0;
    
    private TimeManager _timeManager;
    private float _currentTime;

    private void Start()
    {
        _timeManager = FindAnyObjectByType<TimeManager>();
        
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

    public void SaveGame()
    {
        Vector3 playerPosition = GameObject.FindAnyObjectByType<PlayerController>().transform.position;
        saveData.saveSlots[saveSlotIndex].playerPosition = playerPosition;
        saveData.saveSlots[saveSlotIndex].time = _currentTime;
        saveData.saveSlots[saveSlotIndex].npcPosition = GameObject.FindAnyObjectByType<TestPatrol>().transform.position;
        saveData.saveSlots[saveSlotIndex].lastTimeInFirstScene = _currentTime;
        saveData.saveSlots[saveSlotIndex].lastNpcCorner = GameObject.FindAnyObjectByType<TestPatrol>().lastCorner;
        
        JsonManager.SaveToPlayerPref(playerPrefKey, saveData);
    }

    public void LoadGame()
    { 
        GameObject.FindAnyObjectByType<PlayerController>().transform.position = saveData.saveSlots[saveSlotIndex].playerPosition;
    }

    
    [ContextMenu("Delete All PlayerPrefs")]
    public void DeleteAllPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
    }
}
