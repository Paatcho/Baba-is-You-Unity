using UnityEngine;

public abstract class CollisionState : EntityState
{
    protected CollisionState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }

    public abstract bool CanCollide(Vector2Int direction, EntityController other);

    // Returns true if the collision is successful (push or overlap), false otherwise (stop).
    public abstract void OnCollision(Vector2Int direction, EntityController other);
}