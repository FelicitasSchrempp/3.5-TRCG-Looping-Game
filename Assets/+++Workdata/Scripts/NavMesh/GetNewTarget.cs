using System;
using UnityEngine;

public class GetNewTarget : MonoBehaviour
{
    public Transform newTarget;
    public float timeOfArrival;
    private TestPatrol _testPatrol;

    private void OnTriggerEnter(Collider other)
    {
        _testPatrol = other.GetComponent<TestPatrol>();
        
        _testPatrol.ChangeTargetAndTime(newTarget, timeOfArrival);
    }
}
