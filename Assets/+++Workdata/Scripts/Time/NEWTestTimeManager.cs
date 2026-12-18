using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;

public class NEWTestTimeManager : MonoBehaviour
{
    public static Action OnSceneLoad;
    
    public SaveData saveData;
    private Volume volume;
    private SceneLoader sceneLoader;
    private PlayerInput playerInput;
    
    [SerializeField] private float time;
    public float ReadTime => time;
    
    public int saveSlotIndex = 0;
    
    public bool timeInDialouge = false;
  
    public string playerPrefKey = "default";
    
    public static NEWTestTimeManager instance;
    
    private void Awake()
    {
        // TODO ONLY WORKS WHEN YOU ONLY HAVE ONE VOLUME!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        volume = FindAnyObjectByType<Volume>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        playerInput = FindObjectOfType<PlayerInput>();
        
        Debug.Log("Awake");
        
        volume.weight = 1;
        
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

    private void Start()
    {
        DaylightManager.OnDayReset?.Invoke();
        
        volume.GetComponent<VolumeBlender>().BlendTo(0);
    }

    private IEnumerator AfterBlend() // TODO fix tomorrow how to enable player input after transition? WHERE DO WE ALL THIS ARGHGHGHG!!!????
    {
        volume.GetComponent<VolumeBlender>().BlendTo(0);
        yield return new WaitForSeconds(0.5f);
        playerInput.EnableInputs();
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
     
    private IEnumerator Transition(string scene)
    {
        volume.GetComponent<VolumeBlender>().BlendTo(1);
        playerInput.DisableInputs();
        
        yield return new WaitForSeconds(0.5f);
        
        sceneLoader.LoadSceneByName(scene);
    }

    public void CallTransition(string scene)
    {
       // if (inWinMenu) return;

       // inTransition = true;
        
      //  StartCoroutine(Transition(scene));
    }
}
