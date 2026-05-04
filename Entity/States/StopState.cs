using UnityEngine;

public class StopState : CollisionState
{
    public StopState(EntityController entity) : base(entity, -1)
    {
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        LockStateBase lockState = other.GetState<LockStateBase>();
        
        return lockState != null && lockState.CanUnlock(Entity);
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        Entity.GetState<LockStateBase>().OnCollision(direction, other);
    }
}