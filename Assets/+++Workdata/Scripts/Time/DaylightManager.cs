using System;
using UnityEngine;
using RenderSettings = UnityEngine.RenderSettings;

public class DaylightManager : MonoBehaviour
{
    [Header("Skybox")] 
    public Material daySkybox;
    public Material noonSkybox;
    public Material nightSkybox;

    private Light light;

    [Header("Sun Sphere")] 
    [SerializeField] private float sunSpeed;

    private int currentWaypoint = 0;

    public GameObject sunSphere;
    public Transform[] waypoints;

    public bool ballInDialouge = false;

    [Header("Sun Light")] 
    
    public static Action OnDayReset;

    public GameObject sun;
    public GameObject directionalLight;

    public float timeMultiplier = 1;

    public bool inDialouge = false;


    // private Vector3 sunPosition;

    #region Unity Functions

    private void Awake()
    {
        light = directionalLight.GetComponent<Light>();
    }

    private void Start()
    {
        // sunPosition = new Vector3(0f, 120f, 0f);
        // transform.position = sunPosition;

        sun = gameObject;
    }

    void Update()
    {
        if (waypoints.Length == 0) return;
        if (ballInDialouge) return;

        transform.position = Vector3.MoveTowards(transform.position, waypoints[currentWaypoint].position,
            sunSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, waypoints[currentWaypoint].position) < 0.1f)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Length;
        }

        SunUpdate();
    }

    private void OnEnable()
    {
        OnDayReset += ResetSky;
    }

    private void OnDisable()
    {
        OnDayReset -= ResetSky;
    }

    #endregion
    
    #region Sky Methods
    
    public void ResetSky()
    {
        RenderSettings.skybox = daySkybox;
        
        sunSphere.transform.position = new Vector3(0f, 120f, 0f);
        
        sun.transform.localEulerAngles = new Vector3(0, -30, 0);
        
        light.intensity = 1f;
    }
    
    #endregion


    #region Sun Sphere

    public void StopSunMovement(bool ballDialouge)
    {
        ballInDialouge = ballDialouge;
    }

    #endregion
    
    #region Sun Light

    public void SunUpdate()
    {
        if (inDialouge) return;
        sun.transform.localEulerAngles = new Vector3(Time.timeSinceLevelLoad * timeMultiplier, -30, 0);
    }
    

    public void StopSunRotation(bool dialouge)
    {
        inDialouge = dialouge;
    }

    #endregion
    
    #region Skybox

    public void SetNewSkybox()
    {
       // RenderSettings.skybox = ;
    }
    
    #endregion
}
