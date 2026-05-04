public class TransferEntityCommand : EntityCommand
{
    private readonly EntityData _from;
    
    public TransferEntityCommand(EntityData from, EntityController entity) : base(entity)
    {
        _from = from;
    }

    public override void Animate()
    {
    }

    public override void AnimateUndo()
    {
    }

    public override void Undo()
    {
        Entity.TransferData(_from, true);
        GameManager.Instance.AddToUndoTransferredEntities(Entity);
    }

    public override void Redo()
    {
    }
}