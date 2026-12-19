using System;
using System.Collections;
using System.Diagnostics;
using TMPro;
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
    private TMP_Text _timeText;
    
    [SerializeField] private float time;
    public float ReadTime => time;
    
    public int saveSlotIndex = 0;
    
    public bool timeInDialouge = false;
    private bool _inTransition = false;
  
    public string playerPrefKey = "default";
    
    public static NEWTestTimeManager instance;
    
    private void Awake()
    {
        // TODO ONLY WORKS WHEN YOU ONLY HAVE ONE VOLUME AND ONE TEXT UUUUUUUUUUUUUUUURRRRRRRRRRRRGGGGGGGGGGGGGHHHHHHHHHHHH!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        volume = FindAnyObjectByType<Volume>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        playerInput = FindObjectOfType<PlayerInput>();
        _timeText = FindObjectOfType<TMP_Text>();
        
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
       
       GetSaveData();
    }

    private void Start()
    {
        DaylightManager.OnDayReset?.Invoke();
        
        volume.GetComponent<VolumeBlender>().BlendTo(0);
        playerInput.EnableInputs();
    }

    private IEnumerator AfterBlend() // TODO fix tomorrow how to enable player input after transition? WHERE DO WE ALL THIS ARGHGHGHG!!!????
    {
        yield return new WaitForEndOfFrame();
        
       // GetSaveData();
        
        volume = FindAnyObjectByType<Volume>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        playerInput = FindObjectOfType<PlayerInput>();
        _timeText = FindObjectOfType<TMP_Text>();
        
        playerInput.DisableInputs();
        
        TestPatrol.OnSceneEnter?.Invoke();
        
        volume.GetComponent<VolumeBlender>().BlendTo(0);
        yield return new WaitForSeconds(0.5f);
        playerInput.gameObject.GetComponentInChildren<PlayerController>().StartTemporaryMovement(0.5f);

        _inTransition = false;
        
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
         if (_inTransition) return;

         time += Time.deltaTime / 20; // * 10 fuer schneller

         float roundingTime = Mathf.Round(time * 10.0f) * 0.1f;
         
         _timeText.text = roundingTime.ToString();
     }

     private void GetSaveData()
     {
         Debug.Log("GetSaveData");
         if (PlayerPrefs.HasKey(playerPrefKey))
         {
             saveData = JsonManager.LoadFromPlayerPref<SaveData>(playerPrefKey);
             //LoadGame();
         }
         Debug.Log(saveData.sceneMode);
         if (saveData.sceneMode == SaveData.SceneModeLoad.newGame)
         {
             Debug.Log("New Game");
             time = 6;
             return;
         }
        
         time = saveData.saveSlots[saveSlotIndex].time;
         
         Debug.Log("got saves" + time);
     }

     public void SetTime(bool timeDialouge)
    {
        timeInDialouge = timeDialouge;
    }
     
    private IEnumerator Transition(string scene)
    {
        _inTransition = true;
        
        volume = FindObjectOfType<Volume>();
        volume.GetComponent<VolumeBlender>().BlendTo(1);
        playerInput.DisableInputs();
        
        yield return new WaitForSeconds(0.5f);
        
        sceneLoader.LoadSceneByName(scene);
        
        yield return new WaitForSeconds(0.5f);
        
        StartCoroutine(AfterBlend());
    }

    public void CallTransition(string scene)
    {
       StartCoroutine(Transition(scene));
    }
}
