using System;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.Experimental.AI;
using Random = UnityEngine.Random;

[RequireComponent(typeof(CapsuleCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(NavMeshAgent))]

public class TestPatrol : MonoBehaviour
{
    public static Action<int> OnGoToWaypoint;
    public static Action OnSceneEnter;

    private int HashMovementValue = Animator.StringToHash("MovementValue");
    private int HashDirX = Animator.StringToHash("XDirection");
    private int HashDirY = Animator.StringToHash("YDirection");
    private int HashActionTrigger = Animator.StringToHash("ActionTrigger");
    private int HashActionId = Animator.StringToHash("ActionID");


    #region Inspector

    [Header("Navigation")] [SerializeField]
    private float navmeshPathTimer = .25f;

    [Header("NPC Reference")]
    //[SerializeField] private Animator animator;
    [SerializeField]
    private bool startDirectionIsRight = false;

    [Header("Waypoints")] [SerializeField] private List<Transform> waypoints;
    [SerializeField] private bool waitAtWaypoint = true;
    [SerializeField] private bool randomOrder;
    [SerializeField] private bool canPatrol = true;
    [SerializeField] private Vector2 waitDuration = new Vector2(1, 5);

    #endregion

    #region Private Variables

    private NavMeshAgent _agent;
    private Transform _target;
    private Transform _player;

    private int _currentWaypointIndex = -1;

    private bool _isWaiting;

    private bool _hitWall = false;

    private float _lastNavmeshTime;

    private Coroutine _newWaitpoint;

    private Vector2 _lookDirection;

    private Vector3 _targetBeyond;

    private Rigidbody _rb;

    private Vector3 _firstPos;
    private Vector3 _secondPos;
    private Vector3 _movingDirection;

    #endregion

    public SaveData saveData;

    private NEWTestTimeManager _timeManager;


    public Transform target;

    private NavMeshPath path;
    private NavMeshPath path2;

    public int lastCorner = 0;

    public float _timeOfArrival = 9;
    public float timeOfDeparture;

    public float _currentTime;
    private float _elapsedTime;
    public float _distance;
    public float truedistance;

    private float _timeSinceLastInScene;
    private float _distanceTravelledWhileGone;

    public bool alreadyCalculated = false;

    public string playerPrefKey = "default";


    #region Unity Functions

    private void Awake()
    {
        _timeManager = FindAnyObjectByType<NEWTestTimeManager>();

        _agent = GetComponent<NavMeshAgent>();
        _player = FindFirstObjectByType<PlayerController>().transform;
        _agent.autoBraking = waitAtWaypoint;
        _rb = GetComponent<Rigidbody>();

        path = new NavMeshPath();
        _elapsedTime = 0.0f;

        //SetNewTarget(target);
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey(playerPrefKey))
        {
            saveData = JsonManager.LoadFromPlayerPref<SaveData>(playerPrefKey);
            //LoadGame();
        }

        _agent.updateRotation = false;
        _agent.updateUpAxis = false;

        // SetNextWaypoint();
    }

    private void CheckSchedule()
    {
        if (path.corners.Length == 0) return;

        if (alreadyCalculated) return;

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            _distance += Vector3.Distance(path.corners[i], path.corners[i + 1]);
        }

        alreadyCalculated = true;

        float timeToGetThere = _distance / _agent.speed;

        //  float time = Vector3.Distance(transform.position, target.position) / _agent.speed;

        timeToGetThere = timeToGetThere / 20;
        //Debug.Log(timeToGetThere);

        timeOfDeparture = _timeOfArrival - timeToGetThere;

    }

    public void GetIntoPosition()
    {
        Debug.Log("Hello there");
        
        if (saveData.sceneMode != SaveData.SceneModeLoad.sceneTransition) return;
        
        Debug.Log("GetIntoPosition");
        
        if (_currentTime >= saveData.saveSlots[0].timeOfDeparture)
        {
            transform.position = saveData.saveSlots[0].npcPosition;
            _timeSinceLastInScene = _currentTime - saveData.saveSlots[0].lastTimeInFirstScene;

            _distanceTravelledWhileGone = _timeSinceLastInScene * _agent.speed;
            _distanceTravelledWhileGone = _distanceTravelledWhileGone / 20;

            lastCorner = saveData.saveSlots[0].lastNpcCorner;

            if (path != null)
            {
                Vector3 direction = Vector3.zero;

                if (path.corners.Length < 2)
                {
                    direction = target.position - transform.position;
                }
                else
                {
                    direction = path.corners[lastCorner + 1] - path.corners[lastCorner];
                }

                gameObject.transform.position =
                    gameObject.transform.position + (_distanceTravelledWhileGone * direction);
            }
        }
        else
        {
            transform.position = saveData.saveSlots[0].npcPosition;
        }

    }


    private void CheckCorners()
    {
        if (path.corners.Length == 0) return;
        if (lastCorner + 1 >= path.corners.Length) return;

        if (transform.position == path.corners[lastCorner + 1])
        {
            lastCorner++;
        }
    }


    private void CheckScheduleOLD()
    {
        if (path == null)
        {
            Debug.Log("path");
            return;
        }

        // NavMeshPath path2 = new NavMeshPath();
        //NavMesh.CalculatePath(transform.position, target.position, NavMesh.AllAreas, path2);
        //Debug.Log(path2.corners.Length);

        /* _agent.SetPath() = NavMesh.CalculatePath(transform.position, target.position, NavMesh.AllAreas, path);

         float _distance = 0;

         for (int i = 1; i > path.corners.Length - 1; i++)
         {
             _distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
             Debug.Log(_distance);
         }
         */

        path2 = new NavMeshPath();
        bool pathFound = NavMesh.CalculatePath(transform.position, target.position, NavMesh.AllAreas, path2);

        Debug.Log(path2.corners.Length);

        float truedistance = Vector3.Distance(transform.position, target.position);
        float distance = Vector3.Distance(transform.position, path2.corners[0]);

        Debug.LogError(truedistance);
        Debug.Log(path2.corners[0]);
    }

    private void CheckTime()
    {
        if (timeOfDeparture == 0) return;

        if (_currentTime >= timeOfDeparture)
        {
            SetNewTarget(target);
        }
    }

    public void ChangeTargetAndTime(Transform newTarget, float newTime)
    {
        target = newTarget;
        _timeOfArrival = newTime;
    }

    private void FixedUpdate()
    {
        CheckTime();
        CheckSchedule();
    }

    private void Update()
    {
        CheckCorners();

        _currentTime = _timeManager.ReadTime;

        truedistance = Vector3.Distance(transform.position, target.position);

        _elapsedTime += Time.deltaTime;
        if (_elapsedTime > 1.0f)
        {
            _elapsedTime -= 1.0f;
            NavMesh.CalculatePath(transform.position, target.position, NavMesh.AllAreas, path);
        }

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            Debug.DrawLine(path.corners[i], path.corners[i + 1], Color.red);
        }



        if (_hitWall) return;

        if (!_agent.isStopped)
        {
            CheckIfWaypointIsReached();
        }
        else if (!_agent.isStopped)
        {
            float distance = Vector2.Distance(transform.position, _target.position);

            if (distance <= 1)
            {
                _movingDirection = (transform.position - _firstPos).normalized;
            }

            _firstPos = transform.position;

            if (distance > _agent.stoppingDistance + 0.01f)
            {
                if (_lastNavmeshTime + navmeshPathTimer < Time.time)
                {
                    _agent.SetDestination(_target.position);
                    _lastNavmeshTime = Time.time;
                }
            }
            else if (distance < _agent.stoppingDistance + 0.01f)
            {
                Debug.Log(_movingDirection);
                _rb.linearVelocity = _movingDirection * 7f;
            }
        }
    }

    private void OnEnable()
    {
        OnGoToWaypoint += SetNextWaypoint;

        OnSceneEnter += GetIntoPosition;
    }

    private void OnDisable()
    {
        OnGoToWaypoint -= SetNextWaypoint;

        OnSceneEnter -= GetIntoPosition;
    }

    private void LateUpdate()
    {
        UpdateFacing();
    }

    #endregion

    #region Navigation

    private void UpdateFacing()
    {
        Vector2 velocity = _agent.velocity;

        if (velocity.sqrMagnitude > 0.0001f)
        {
            _lookDirection = velocity.normalized;
        }
    }


    public void StopPatrolForDialogue()
    {

    }

    public void StopPatrol()
    {
        _agent.isStopped = true;
    }

    public void ResumePatrol()
    {
        _agent.isStopped = false;
    }

    public void TogglePatrol()
    {
        _agent.isStopped = !_agent.isStopped;
        canPatrol = !canPatrol;
    }

    public void SetNewTarget(Transform newTarget)
    {
        _target = newTarget;
        _agent.isStopped = false;
        canPatrol = false;
        _agent.SetDestination(_target.position);
    }

    public void SetNewWaypoints(List<Transform> newWaypoints)
    {
        waypoints = newWaypoints;
        canPatrol = true;
        ResumePatrol();
    }

    public void SetNextWaypoint(int waypoint)
    {
        // _currentWaypointIndex = (_currentWaypointIndex + 1) % waypoints.Count;

        _target = waypoints[waypoint];
        _agent.SetDestination(_target.position);
    }

    private void CheckIfWaypointIsReached()
    {
        if (_isWaiting) return;
        if (_agent.pathPending) return;

        if (_agent.remainingDistance <= _agent.stoppingDistance + 0.01f)
        {

        }
    }

    private IEnumerator WaitBeforeNextWaypoint(float duration)
    {
        _isWaiting = true;
        yield return new WaitForSeconds(duration);
        _isWaiting = false;
        //SetNextWaypoint();
    }

    public void HitWall()
    {
        _hitWall = true;
        _agent.isStopped = true;
        // TODO get facing direction and put vecotr in opposite
        // TODO make him charge through player somehoiw before rounding back on him

        Vector2 pushBack = _rb.linearVelocity;


        _rb.AddForce(pushBack * 5);
    }

    #endregion
}
