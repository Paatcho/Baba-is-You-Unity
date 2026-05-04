public class ShutState : LockState<OpenState>
{
    public ShutState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }
}