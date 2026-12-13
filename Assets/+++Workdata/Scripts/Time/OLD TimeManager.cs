using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class OLDTimeManager : MonoBehaviour
{
    /*
    public UnityEvent OnTransitionStart;
    public UnityEvent OnWakeUp;
    
    public MenuManager menuManager;

    private Interaction middleBadInteraction;
    
    public SceneLoader sceneLoader;
    
    public TMP_Text timeText;
    
    
  
    public GameObject item;
    
    public Volume volume;

    [SerializeField] private float time;
    public float ReadTime => time;
    
    public bool alreadyAnimation = false;
    public bool timeInDialouge = false;

    public bool collectedItem = false;
    public bool returnedItem = false;
    
    public bool inWinMenu = false;
    public bool inTransition = false;
    
    private void Awake()
    {
        volume.weight = 1;
    }
    
     private void Start()
    {
        OnWakeUp?.Invoke();
        
        SunRotation.OnSunReset?.Invoke();
        
        time = 6;
        
       
        
       


        // light.transform.rotation = Quaternion.Euler(50f, directionalLight.transform.rotation.y,  directionalLight.transform.rotation.z);

        //  StartCoroutine(ChangeSkybox());

        // Hours();
    }

    private void Update()
    {
        if (timeInDialouge) return;
        
        time += Time.deltaTime * 0.3f; // * 10 fuer schneller
            
       // float lightRotationX = light.transform.rotation.eulerAngles.x;
      //  lightRotationX += 1 * Time.deltaTime;
      //  light.transform.rotation = Quaternion.Euler(lightRotationX, -30f, 0f);
        
        timeText.text = Mathf.Round(time).ToString();

        if (time >= 12 && time <= 20)
        {
            RenderSettings.skybox = noonSkybox;
            //light.intensity = Mathf.Lerp(1f, 0.5f, Time.deltaTime * 100);
            light.intensity = 0.5f;
           // light.transform.rotation = Quaternion.Euler(165f, directionalLight.transform.rotation.y,  directionalLight.transform.rotation.z);
           
           sunSphere = gameObject;
        }
        
        if (time >= 20)
        {
            RenderSettings.skybox = nightSkybox;
           // light.intensity = Mathf.Lerp(0.5f, 0f, Time.deltaTime);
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


        CheckRoutineArchibald();
        CheckRoutineNOTArchibald();
        TriggerSchedule();
    }

    private IEnumerator Transition()
    {
        OnTransitionStart?.Invoke();

        yield return new WaitForSeconds(1.5f);
        
        sceneLoader.LoadSceneByName("Prototype");
    }

    public void CallTransition()
    {
        if (inWinMenu) return;

        inTransition = true;
        
        StartCoroutine(Transition());
    }

   

    private void Hours()
    {
        for (int i = 0; i <= 24; i++)
        {
            Debug.Log(i);

            if (i == 6)
            {
                RenderSettings.skybox = daySkybox;
            }

            if (i == 16)
            {
                RenderSettings.skybox = noonSkybox;
            }

            if (i == 22)
            {
                RenderSettings.skybox = nightSkybox;
            }

            if (i == 24)
            {
                i = 0;
                // Hours();
                break;
            }
        }
    }

    public void SetTime(bool timeDialouge)
    {
        timeInDialouge = timeDialouge;
    }


    private IEnumerator ChangeSkybox()
    {
        yield return new WaitForSeconds(10f);

        RenderSettings.skybox = noonSkybox;

        yield return new WaitForSeconds(10f);

        RenderSettings.skybox = nightSkybox;

        yield return new WaitForSeconds(10f);

        RenderSettings.skybox = daySkybox;

        //  StartCoroutine(ChangeSkybox());
    }
    
    public void SetAnimationAction(int actionId)
    { 
        archibaldAnimator.SetTrigger(HashActionTrigger); 
        archibaldAnimator.SetInteger(HashActionId, actionId);
    } 
    
    public void SetAnimationAction2(int actionId)
    { 
        notArchibaldAnimator.SetTrigger(HashActionTrigger); 
        notArchibaldAnimator.SetInteger(HashActionId, actionId);
    }
    
    */ 
}
