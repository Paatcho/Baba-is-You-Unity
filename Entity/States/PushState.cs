using UnityEngine;

public class PushState : CollisionState
{
    public PushState(EntityController entity) : base(entity, -2)
    {
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        LockStateBase lockState = other.GetState<LockStateBase>();
        
        return Entity.CanMove(direction) || (lockState != null && lockState.CanUnlock(Entity));
    }

    // Returns true if the entity was moved due to the push, false otherwise.
    // If OPEN/PUSH collision, don't move.
    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        LockStateBase lockState = other.GetState<LockStateBase>();
        
        if (lockState != null && lockState.CanUnlock(Entity))
        {
            Entity.GetState<LockStateBase>().OnCollision(direction, other);
            return;
        }
        
        Entity.RegisterMove(direction);
    }
}