public abstract class EntityCommand : ICommand
{
    protected EntityCommand(EntityController entity)
    {
        Entity = entity;
    }
    
    protected readonly EntityController Entity;
    public abstract void Animate();
    public abstract void AnimateUndo();
    public abstract void Undo();
    public abstract void Redo();
}