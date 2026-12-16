using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class TimeManager : MonoBehaviour
{
    public UnityEvent OnTransitionStart;
    public UnityEvent OnWakeUp;
    public UnityEvent OnDelayWakeUp;
    
    public MenuManager menuManager;
    public SceneLoader sceneLoader;
    
    public TMP_Text timeText;
    
    public Volume volume;

    [SerializeField] private float time;
    public float ReadTime => time;
    
    public bool timeInDialouge = false;
    public bool collectedItem = false;
    public bool inWinMenu = false;
    public bool inTransition = false;
    
    private void Awake()
    {
        volume.weight = 1;
    }
    
     private void Start()
    {
        StartCoroutine(DelayedWakeUp());
        
        DaylightManager.OnDayReset?.Invoke();
        
        time = 6;
    }

    private IEnumerator DelayedWakeUp()
    {
        OnWakeUp?.Invoke();
        yield return new  WaitForSeconds(3f); // 1.5 fuer schwarzblende timing
        OnDelayWakeUp?.Invoke();
    }

    public void ShowTime()
    {
        Debug.Log(time);
    }

    private void Update()
    {
        if (timeInDialouge) return;
        
        time += Time.deltaTime / 50; // * 10 fuer schneller
        
        
        timeText.text = time.ToString();

        /*  if (time >= 12 && time <= 20)
        {
            RenderSettings.skybox = noonSkybox;
            light.intensity = 0.5f;
           
           sunSphere = gameObject;
        }}
        
        if (time >= 20)
        {
            RenderSettings.skybox = nightSkybox;
            light.intensity = 0;
        }

        if (time >= 24)
        {
            time = 1;
        }

        if (time <= 5 && time >= 4.9f)
        {
            if (returnedItem)
            {
                menuManager.OpenWinMenu();
            }
            
            else if (!returnedItem)
            {
                StartCoroutine(Transition());
            }
        }
        */
    }

    private IEnumerator Transition(string scene)
    {
        OnTransitionStart?.Invoke();

        yield return new WaitForSeconds(0.5f);
        
        sceneLoader.LoadSceneByName(scene);
    }

    public void CallTransition(string scene)
    {
        if (inWinMenu) return;

        inTransition = true;
        
        StartCoroutine(Transition(scene));
    }

    public void SetTime(bool timeDialouge)
    {
        timeInDialouge = timeDialouge;
    }
}
