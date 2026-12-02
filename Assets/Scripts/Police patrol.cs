using UnityEngine;
using UnityEngine.AI;

public class Policepatrol : MonoBehaviour
{
    public GameObject target;

    [Header("Distancias")]
    public float detectionRadius = 10f;
    public float stopDistance = 1.5f;

    [Header("Ruta")]
    public Transform[] waypoints;
    public float waypointTolerance = 0.5f;

    NavMeshAgent agent;
    int waypointIndex = 0;
    bool patrolling = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null)
        {
            Patrol();
            return;
        }

        Vector3 targetPos = target.transform.position;
        float distance = Vector3.Distance(transform.position, targetPos);

        if (distance > detectionRadius)
        {
            Patrol();
            return;
        }

        patrolling = false;
        Seek(targetPos, distance);
    }

    void Seek(Vector3 location, float distance)
    {
        if (distance <= stopDistance)
        {
            agent.ResetPath();
            return;
        }

        Vector3 dirToTarget = (location - transform.position).normalized;
        Vector3 destination = location - dirToTarget * stopDistance;
        agent.SetDestination(destination);
    }

    void Patrol()
    {
        if (waypoints == null || waypoints.Length == 0)
        {
            agent.ResetPath();
            return;
        }

        if (!patrolling)
        {
            patrolling = true;
            agent.SetDestination(waypoints[waypointIndex].position);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= waypointTolerance)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
            agent.SetDestination(waypoints[waypointIndex].position);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stopDistance);

        if (waypoints == null) return;
        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawSphere(waypoints[i].position, 0.3f);
            Transform next = waypoints[(i + 1) % waypoints.Length];
            if (next != null) Gizmos.DrawLine(waypoints[i].position, next.position);
        }
    }
}
