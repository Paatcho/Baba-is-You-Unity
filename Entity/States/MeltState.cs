using System.Collections.Generic;
using UnityEngine;

public class MeltState : CollisionState
{
    public MeltState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }
    
    public override void OnStateAdded()
    {
        base.OnStateAdded();

        List<EntityController> overlapEntities = GameManager.Instance.GetEntitiesAt(Entity.Position);
        
        foreach (EntityController other in overlapEntities)
        {
            if (other.HasState<HotState>())
            {
                CommandInvoker.Instance.CreateDieCommand(Entity);
            }
        }
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        if (other.HasState<HotState>())
        {
            CommandInvoker.Instance.CreateDieCommand(Entity);
        }
    }
}