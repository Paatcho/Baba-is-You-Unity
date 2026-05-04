using UnityEngine;

public class SinkState : CollisionState
{
    public SinkState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        CommandInvoker.Instance.CreateDieCommand(Entity);
                
        if (Entity != other)
        {
            CommandInvoker.Instance.CreateDieCommand(other);
        }
    }
}