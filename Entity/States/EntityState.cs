public abstract class EntityState
{
    // STATE PATTERN IMPLEMENTATION
    
    protected readonly EntityController Entity;
    public readonly int Priority;
    
    protected EntityState(EntityController entity, int priority = 0)
    {
        Entity = entity;
        Priority = priority;
    }
    
    public virtual void OnStateAdded() { }
    
    public virtual void OnStateRemoved() { }
}