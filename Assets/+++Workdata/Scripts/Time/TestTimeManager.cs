using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class TestTimeManager : MonoBehaviour
{
    public static Action OnSceneLoad;
    
    public SaveData saveData;
    
    [SerializeField] private float time;
    public float ReadTime => time;
    
    public int saveSlotIndex = 0;
    
    public bool timeInDialouge = false;
  
    public string playerPrefKey = "default";
    
    public static TestTimeManager instance;
    
    private void Awake()
    {
        Debug.Log("Awake");
        
       if (instance == null)
        {
            DontDestroyOnLoad(this.gameObject);
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

     private void OnEnable()
     {
         OnSceneLoad += GetSaveData;
     }

     private void OnDisable()
     {
         OnSceneLoad -=  GetSaveData;
     }

     private void Update()
     {
         if (timeInDialouge) return;

         time += Time.deltaTime / 20; // * 10 fuer schneller
     }

     private void GetSaveData()
     {
         Debug.Log("aarsjkughduigfdi<ghid");
         
         if (PlayerPrefs.HasKey(playerPrefKey))
         {
             saveData = JsonManager.LoadFromPlayerPref<SaveData>(playerPrefKey);
             //LoadGame();
         }
         
         if (saveData.sceneMode == SaveData.SceneModeLoad.newGame)
         {
             time = 6;
             return;
         }
        
         time = saveData.saveSlots[saveSlotIndex].time;
         
         Debug.Log("got saves" + time);
         
         TestPatrol.OnSceneEnter?.Invoke();
     }

     public void SetTime(bool timeDialouge)
    {
        timeInDialouge = timeDialouge;
    }
}
