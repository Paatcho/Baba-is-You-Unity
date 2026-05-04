public class OpenState : LockState<ShutState>
{
    public OpenState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }
}