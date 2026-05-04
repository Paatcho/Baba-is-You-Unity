public class DieEntityCommand : EntityCommand
{
    public DieEntityCommand(EntityController entity) : base(entity)
    {
    }

    public override void Animate()
    {
    }

    public override void AnimateUndo()
    {
    }

    public override void Undo()
    {
        Entity.Revive();
    }

    public override void Redo()
    {
        Entity.Die();
    }
}