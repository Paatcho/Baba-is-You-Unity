using System.Collections.Generic;
using UnityEngine;

public class YouState : CollisionState
{
    public YouState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }

    public override void OnStateAdded()
    {
        base.OnStateAdded();
        
        GameManager.Instance.AddYouEntity(Entity);
        
        if (GameManager.Instance.IsStatePresentAt<WinState>(Entity.Position))
        {
            GameManager.Instance.Win();
        }
        
        List<EntityController> overlapEntities = GameManager.Instance.GetEntitiesAt(Entity.Position);
        
        foreach (EntityController entity in overlapEntities)
        {
            if (entity.HasState<DefeatState>())
            {
                CommandInvoker.Instance.CreateDieCommand(Entity);
            }
        }
    }

    public override void OnStateRemoved()
    {
        base.OnStateRemoved();
        
        GameManager.Instance.RemoveYouEntity(Entity);
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        if (other.HasState<WinState>())
        {
            GameManager.Instance.Win();
        }

        if (other.HasState<DefeatState>())
        {
            CommandInvoker.Instance.CreateDieCommand(Entity);
        }
    }
}