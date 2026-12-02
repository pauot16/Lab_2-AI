using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "OpenDoor", story: "Open door [DoorBlocker] using [HasKey] [HasTool] and set [DoorOpen]", category: "Action", id: "dbaf1246c51c6d92b04cd9b615be35c7")]
public partial class OpenDoorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        if (DoorOpen.Value) { 
            return Status.Success; 
        }

        if (DoorBlocker.Value == null || (!HasKey.Value && !HasTool.Value)) { 
            return Status.Failure; 
        }

        DoorBlocker.Value.SetActive(false);
        DoorOpen.Value = true;
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

