using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class LockState<TOtherLockState> : LockStateBase where TOtherLockState : LockStateBase
{
    // OPEN and CLOSE states are totally interchangeable, so their behavior can be defined in a single class.
    
    public LockState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }
    
    public override void OnStateAdded()
    {
        base.OnStateAdded();

        List<EntityController> overlapEntities = GameManager.Instance.GetEntitiesAt(Entity.Position);
        
        foreach (EntityController other in overlapEntities)
        {
            if (other.HasState<TOtherLockState>())
            {
                CommandInvoker.Instance.CreateDieCommand(Entity);
                
                if (Entity != other)
                {
                    CommandInvoker.Instance.CreateDieCommand(other);
                }
            }
        }
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        if (CanUnlock(other))
        {
            CommandInvoker.Instance.CreateDieCommand(Entity);
                
            if (Entity != other)
            {
                CommandInvoker.Instance.CreateDieCommand(other);
            }
        }
    }

    public override bool CanUnlock(EntityController other)
    {
        return other.HasState<TOtherLockState>();
    }
}