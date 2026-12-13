using UnityEngine;

public class Dumps : MonoBehaviour
{
   /* private int HashActionTrigger = Animator.StringToHash("ActionTrigger");
    private int HashActionId = Animator.StringToHash("ActionID");
    

    public NavMeshPatrol PatrolArchibald;
    public NavMeshPatrol PatrolNOTArchibald;
    
    public MenuManager menuManager;
    
    private MultipleInteractable middleTrigger;
    private MultipleInteractable archibaldTrigger;
    private MultipleInteractable NOTArchibaldTrigger;
    private MultipleInteractable cliffTrigger;

    private Interaction middleBadInteraction;
    
    public Animator archibaldAnimator;
    public Animator notArchibaldAnimator;
    
    public GameObject item;
    
    public Collider middleCollider;
    public Collider archibaldCollider;
    public Collider NOTArchibaldCollider;
    public Collider cliffCollider;

    private int hat;

    public bool collectedItem = false;
    public bool returnedItem = false;
    
   
    
    private void Awake()
    {
        middleTrigger = middleCollider.gameObject.GetComponent<MultipleInteractable>();
        archibaldTrigger = archibaldCollider.gameObject.GetComponent<MultipleInteractable>();
        NOTArchibaldTrigger = NOTArchibaldCollider.gameObject.GetComponent<MultipleInteractable>();
        cliffTrigger = cliffCollider.gameObject.GetComponent<MultipleInteractable>();
        
        middleBadInteraction = middleTrigger.gameObject.GetComponent<Interaction>();
        
        
        
        
        middleCollider.enabled = true;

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
    
    */
}
