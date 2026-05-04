using System.Collections.Generic;
using UnityEngine;

public class DefeatState : CollisionState
{
    public DefeatState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }
    
    public override void OnStateAdded()
    {
        base.OnStateAdded();

        List<EntityController> overlapEntities = GameManager.Instance.GetEntitiesAt(Entity.Position);
        
        foreach (EntityController entity in overlapEntities)
        {
            if (entity.HasState<YouState>())
            {
                CommandInvoker.Instance.CreateDieCommand(entity);
            }
        }
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        if (other.HasState<YouState>())
        {
            CommandInvoker.Instance.CreateDieCommand(other);
        }
    }
}