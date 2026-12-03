using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;


public enum ThiefState
{
    Wander,
    Robbery,
    Hiding,
    Hidden
}
public class Thief : MonoBehaviour
{
    private NavMeshAgent agent;

    [Header("Wander Settings")]
    public float wanderRadius = 15f;
    public float wanderWaitTime = 1f;

    private float wanderTimer = 0.2f;

    private ThiefState currentState = ThiefState.Wander;

    [Header("Police Detection")]
    public Transform police;
    public Transform key;
    public Transform tool;
    public Transform treasure;
    public Transform door;

    public float policeDistance = 10f;

    [Header("Retry Settings")]
    public float retryWaitTime = 2f;

    private float retryTimer = 0f;
    private bool isWaitingToRetry = false;

    [Header("Inventory")]
    public bool hasKey = false;
    public bool hasTool = false;
    public bool hasTreasure = false;

    [Header("Pickup Settings")]
    public float pickupDistance = 1.5f;

    [Header("Hiding Settings")]
    public Transform[] refuges;
    private Transform targetRefuge;

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform == key)
        {
            hasKey = true;
            key.gameObject.SetActive(false);
        }
        if (other.transform == tool)
        {
            hasTool = true;
            tool.gameObject.SetActive(false);
        }
        if (other.transform == treasure)
        {
            hasTreasure = true;
            treasure.gameObject.SetActive(false);
        }
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = 1.5f;

        Wander();
    }

    void Update()
    {
        switch (currentState)
        {
            case ThiefState.Wander:
               UpdateWander();
                break;
            case ThiefState.Robbery:
               UpdateRobbery();
                break;
            case ThiefState.Hiding:
                UpdateHiding();
                break;
            case ThiefState.Hidden:
                
                break;
        }
    
    }

    void Wander()
    {
        Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;

        randomDirection += transform.position;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void UpdateWander()
    {

        if(isWaitingToRetry)
        {
            retryTimer += Time.deltaTime;

            if(retryTimer < retryWaitTime)
                return;
            
            isWaitingToRetry = false; 
            retryWaitTime = 0f; 
        }

        CheckPoliceDistance();

        if(currentState != ThiefState.Wander)
        {
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            wanderTimer += Time.deltaTime;

           if (wanderTimer >= wanderWaitTime)
           {
              wanderTimer = 0f;
               Wander();
           }
        }
    }

    bool IsPoliceFar()
    {
        float distanceToKey = Vector3.Distance(police.position, key.position);
        float distanceToDoor = Vector3.Distance(police.position, door.position);

        return distanceToKey > policeDistance &&
            distanceToDoor > policeDistance;
    }       

    void CheckPoliceDistance()
    {
        

        if (IsPoliceFar())
        {
            currentState = ThiefState.Robbery;
            agent.ResetPath();
        }
    }

    void UpdateRobbery()
    {
        if (!IsPoliceFar())
        {
            currentState = ThiefState.Wander;
            agent.ResetPath();

            isWaitingToRetry = true;
            retryTimer = 0f;
        }
    }

    void UpdateHiding()
    {
        if (targetRefuge == null)
        {
            float shortestDistance = Mathf.Infinity;

            foreach (Transform refuge in refuges)
            {
                if (refuges == null)
                    continue;

                float distance = Vector3.Distance(transform.position, refuge.position);

                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    targetRefuge = refuge;
                }
            }
            
            if (targetRefuge == null)
            {
                Debug.LogError("No hay refugios asignados");
                return;
            }

            agent.SetDestination(targetRefuge.position);
        }
        if (!agent.pathPending && 
            agent.remainingDistance <= agent.stoppingDistance)
        {
            currentState = ThiefState.Hidden;
            agent.ResetPath();
        }
    }

}
