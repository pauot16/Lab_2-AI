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

    [Header("Door Settings")]
    public Collider doorBlocker;
    public MeshRenderer doorRenderer;
    public Transform doorPoint;
    public bool doorOpen = false;
    public NavMeshObstacle doorObstacle;

    private bool goingToDoor = false;
    private bool goingToTreasure = false;
    private bool goingToResource = false;
    private Transform targetResource;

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
        Debug.Log("Trigger detectado: " + other.name);


        if (other.transform == key)
        {
            hasKey = true;
            key.gameObject.SetActive(false);

            goingToResource = false;
            targetResource = null;
        }
        if (other.transform == tool)
        {
            hasTool = true;
            tool.gameObject.SetActive(false);

            goingToResource = false;
            targetResource = null;
        }
        if (other.transform == treasure)
        {
            hasTreasure = true;
            treasure.gameObject.SetActive(false);

            goingToTreasure = false;
            agent.ResetPath();

            currentState = ThiefState.Hiding;
        }
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = 6f;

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
                UpdateHidden();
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

            goingToDoor = false;
            goingToResource = false;
            goingToTreasure = false;
            targetResource = null;

            return;
        }

        if (hasKey || hasTool)
        {
            GoToDoor();
            return;
        }

        if(key != null && key.gameObject.activeSelf)
        {
            targetResource = key;
        }
        else if(tool != null && tool.gameObject.activeSelf)
        {
            targetResource = tool;
        }
        else 
        {
            currentState = ThiefState.Wander;
            agent.ResetPath();
            return;
        }

        GoToResources();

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

    void OpenDoor()
    {
        if (doorOpen) return;

        if (!hasKey && !hasTool)
        {
            Debug.Log("No Key or tool");
            return;
        }

        doorBlocker.enabled = false;
        doorRenderer.enabled = false;
        doorObstacle.enabled = false;

        doorOpen = true;
        Debug.Log("Door opened");
    }

    void GoToDoor()
    {
        if (doorOpen)
        {
            GoToTreasure();
            return;
        }

        if (!goingToDoor)
        {
            agent.SetDestination(doorPoint.position);
            goingToDoor = true;
        }

        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            goingToDoor = false;
            OpenDoor();
        }
    }

    void GoToTreasure()
    {
        if (!goingToTreasure)
        {
            agent.SetDestination(treasure.position);
            goingToTreasure = true;
            Debug.Log("Going to treasure");
        }
    }

    void GoToResources()
    {
        if(goingToResource || targetResource == null)
            return;

        agent.SetDestination(targetResource.position);
        goingToResource = true;
    }

    void UpdateHidden()
    {
        if (targetRefuge == null)
            return;

        float distanceToPolice = Vector3.Distance(
            police.position,
            targetRefuge.position
        );

        if (distanceToPolice < policeDistance)
        {
            Transform newRefuge = null;
            float shortestDistance = Mathf.Infinity;

            foreach (Transform refuge in refuges)
            {
                if (refuge == null || refuge == targetRefuge)
                    continue;

                float distanceFromPolice = Vector3.Distance(
                    police.position,
                    refuge.position
                );

                float distanceFromThief = Vector3.Distance(
                    transform.position,
                    refuge.position
                );

                if (distanceFromPolice > policeDistance &&
                    distanceFromThief < shortestDistance)
                {
                    shortestDistance = distanceFromThief;
                    newRefuge = refuge;
                }
            }

            if (newRefuge != null)
            {
                targetRefuge = newRefuge;
                currentState = ThiefState.Hiding;

                agent.SetDestination(targetRefuge.position);
            }
        }
    }
}
