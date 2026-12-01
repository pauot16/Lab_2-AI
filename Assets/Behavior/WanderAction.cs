using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using System.Diagnostics; //NavMeshAgent

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wander", story: "The thief slowly wanders between random destinations while the police officer guards the treasure", category: "Action", id: "4618dd20b8513341ea272c016189bde7")]
[DebuggerDisplay("{" + nameof(GetDebuggerDisplay) + "(),nq}")]
public partial class WanderAction : Action
{
    [SerializeReference]
    public BlackboardVariable<float> WanderRadius = new BlackboardVariable<float>(5f);

    private NavMeshAgent m_agent;

    [SerializeReference]
    public BlackboardVariable<GameObject> Thief;

    protected override Status OnStart()
    {
        UnityEngine.Debug.Log("Wander: OnStart ejecutado");

        if (Thief.Value == null)
            return Status.Failure;

        m_agent = Thief.Value.GetComponent<NavMeshAgent>();

        if (m_agent == null)
        {
            UnityEngine.Debug.LogError("Wander: No se encuentra el NavMeshAgent");
            return Status.Failure;
        }

        if (!m_agent.isOnNavMesh)
        {
            UnityEngine.Debug.LogError("Wander: El Thief no está sobre el NavMesh");
            return Status.Failure;
        }

        UnityEngine.Debug.Log("Wander: NavMeshAgent encontrado y sobre el NavMesh");

        bool destinationSet = SetRandomDestination();

        UnityEngine.Debug.Log("Wander: ¿Destino asignado? " + destinationSet);

        return Status.Running;
    }

    private bool SetRandomDestination()
    {
        Vector3 randomPoint = m_agent.transform.position +
            UnityEngine.Random.insideUnitSphere * WanderRadius.Value;

        randomPoint.y = m_agent.transform.position.y;

        if (NavMesh.SamplePosition(
            randomPoint,
            out NavMeshHit hit,
            2f,
            NavMesh.AllAreas))
        {
            return m_agent.SetDestination(hit.position);
        }

        return false;
    }

    protected override Status OnUpdate()
    {

        if (m_agent == null)
            return Status.Failure;

        if (m_agent.pathPending)
            return Status.Running;
        UnityEngine.Debug.Log("Velocidad: " + m_agent.velocity.magnitude +
                                " | Distancia: " + m_agent.remainingDistance +
                                " | Tiene ruta: " + m_agent.hasPath);

        if (m_agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            SetRandomDestination();
            return Status.Running;
        }

        if (m_agent.pathPending)
            return Status.Running;

        if (!m_agent.hasPath)
        {
            SetRandomDestination();
            return Status.Running;
        }

        if (m_agent.remainingDistance <= m_agent.stoppingDistance + 0.1f)
        {
            SetRandomDestination();
        }

        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (m_agent != null && m_agent.isOnNavMesh)
        {
            m_agent.ResetPath();
        }
    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}

