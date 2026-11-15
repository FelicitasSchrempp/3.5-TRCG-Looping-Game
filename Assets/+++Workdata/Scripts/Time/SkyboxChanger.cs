using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using RenderSettings = UnityEngine.RenderSettings;

public class SkyboxChanger : MonoBehaviour
{
    private int HashActionTrigger = Animator.StringToHash("ActionTrigger");
    private int HashActionId = Animator.StringToHash("ActionID");
    
    
    public UnityEvent OnTransitionStart;
    public UnityEvent OnWakeUp;

    public NavMeshPatrol PatrolArchibald;
    public NavMeshPatrol PatrolNOTArchibald;
    
    public MenuManager menuManager;
    
    private MultipleInteractable middleTrigger;
    private MultipleInteractable archibaldTrigger;
    private MultipleInteractable NOTArchibaldTrigger;
    private MultipleInteractable cliffTrigger;

    private Interaction middleBadInteraction;
    
    public SceneLoader sceneLoader;
    
    public TMP_Text timeText;
    
    public Animator archibaldAnimator;
    public Animator notArchibaldAnimator;
    
    public Material daySkybox;
    public Material noonSkybox;
    public Material nightSkybox;
    
    public GameObject directionalLight;
    public GameObject sunSphere;
    public GameObject item;
    
    public Collider middleCollider;
    public Collider archibaldCollider;
    public Collider NOTArchibaldCollider;
    public Collider cliffCollider;
    
    private Light light;
    
    public Volume volume;

    [SerializeField] private float time;
    public float ReadTime => time;

    private int hat;

    public bool alreadyAnimation = false;
    public bool timeInDialouge = false;

    public bool collectedItem = false;
    public bool returnedItem = false;
    
    public bool inWinMenu = false;
    public bool inTransition = false;

    private void Awake()
    {
        volume.weight = 1;
        light = directionalLight.GetComponent<Light>();
        
        middleTrigger = middleCollider.gameObject.GetComponent<MultipleInteractable>();
        archibaldTrigger = archibaldCollider.gameObject.GetComponent<MultipleInteractable>();
        NOTArchibaldTrigger = NOTArchibaldCollider.gameObject.GetComponent<MultipleInteractable>();
        cliffTrigger = cliffCollider.gameObject.GetComponent<MultipleInteractable>();
        
        middleBadInteraction = middleTrigger.gameObject.GetComponent<Interaction>();
    }

    private void Start()
    {
        OnWakeUp?.Invoke();
        
        SunRotation.OnSunReset?.Invoke();
        
        time = 6;
        
        RenderSettings.skybox = daySkybox;
        light.intensity = 1f;
        
        sunSphere.transform.position = new Vector3(0f, 120f, 0f);

        middleCollider.enabled = true;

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

    private void CheckRoutineArchibald()
    {
        if (time >= 6 && time <= 7)
        {
            PatrolArchibald.SetNextWaypoint(0);
        }
        
        if (time >= 11 && time <= 12)
        {
            PatrolArchibald.SetNextWaypoint(1);
        }
        
        if (time >= 17 && time <= 18)
        {
            PatrolArchibald.SetNextWaypoint(2);
        }

        if (returnedItem) return;
        
        if (time >= 22 && time <= 23)
        {
            PatrolArchibald.SetNextWaypoint(3);
        }
        
        if (time >= 1.2 && time <= 2)
        {
            if (alreadyAnimation) return;
            
            SetAnimationAction(1);
            alreadyAnimation = true;
        }
        
        if (time >= 2.5 && time <= 3)
        {
            PatrolArchibald.gameObject.SetActive(false);
        }
    }
    
    private void CheckRoutineNOTArchibald()
    {
        if (time >= 6 && time <= 7)
        {
            PatrolNOTArchibald.SetNextWaypoint(0);
        }
        
        if (time >= 11 && time <= 12)
        {
            PatrolNOTArchibald.SetNextWaypoint(1);
        }
        
        if (time >= 11.2 && time <= 12)
        {
            DropItem();
        }

        if (time >= 15 && time <= 16)
        {
            KillItem();
        }
        
        if (time >= 17 && time <= 18)
        {
            PatrolNOTArchibald.SetNextWaypoint(2);
        }
        
        if (returnedItem) return;
        
        if (time >= 22 && time <= 23)
        {
            PatrolNOTArchibald.SetNextWaypoint(3);
        }
        
        if (time >= 0 && time <= 1)
        {
            SetAnimationAction2(2);
        }
    }

    private void TriggerSchedule()
    {
        if (time >= 11 && time <= 12)
        {
            middleCollider.enabled  = false;
            middleTrigger.Unhover();
        }
        
        if (time >= 11.5 && time <= 12)
        {
            archibaldCollider.enabled = true;
            NOTArchibaldCollider.enabled = true;
        }
        
        if (time >= 17 && time <= 18)
        {
            archibaldCollider.enabled = false;
            NOTArchibaldCollider.enabled = false;
            archibaldTrigger.Unhover();
            NOTArchibaldTrigger.Unhover();

            if (!returnedItem)
            {
                middleBadInteraction.SetInteractionIndex(1);
            }
        }
        
        if (time >= 17.5 && time <= 18)
        {
            middleCollider.enabled = true;
        }
        
        if (returnedItem) return;
        
        if (time >= 23 && time <= 24)
        {
            middleCollider.enabled = false;
            middleTrigger.Unhover();
            cliffCollider.enabled = true;
        }
    }

    private void DropItem()
    { 
        item.SetActive(true);
    }

    private void KillItem()
    {
        if (collectedItem) return;
        item.SetActive(false);
    }

    public void CollectedItem(bool collected)
    {
        collectedItem = collected;
    }

    public void ReturnItem(bool returned)
    {
        returnedItem = returned;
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
}
