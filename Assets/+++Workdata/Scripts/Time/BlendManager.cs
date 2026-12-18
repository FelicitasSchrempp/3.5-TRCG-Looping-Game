using System.Collections;
using NUnit.Framework.Internal;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;

public class BlendManager : MonoBehaviour
{
    public UnityEvent OnTransitionStart;
    public UnityEvent OnWakeUp;
    public UnityEvent OnDelayWakeUp;
    
    public SceneLoader sceneLoader;
    private TestTimeManager testTimeManager;
    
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
        testTimeManager = TestTimeManager.instance;
        
        volume.weight = 1;
        Debug.Log("blend awake");
        TestTimeManager.OnSceneLoad?.Invoke();
    }
    
     private void Start()
     {
         StartCoroutine(DelayedWakeUp());
         
         DaylightManager.OnDayReset?.Invoke();
         
         //TestPatrol.OnSceneEnter?.Invoke();
    }

    private IEnumerator DelayedWakeUp()
    {
        OnWakeUp?.Invoke();
        yield return new  WaitForSeconds(1.5f); // 1.5 fuer schwarzblende timing
        OnDelayWakeUp?.Invoke();
    }
    
    private void Update()
    {
        time = testTimeManager.ReadTime;
        timeText.text = Mathf.Round(time).ToString();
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
}
