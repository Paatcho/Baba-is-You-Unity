using UnityEngine;

public abstract class LockStateBase : CollisionState
{
    public LockStateBase(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }

    public abstract bool CanUnlock(EntityController entity);
}