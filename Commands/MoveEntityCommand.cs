using UnityEngine;

public class MoveEntityCommand : EntityCommand
{
    private readonly MoveEntityCommandData _data;

    public MoveEntityCommand(EntityController entity, MoveEntityCommandData data) : base(entity)
    {
        _data = data;
    }

    public override void Animate()
    {
        Entity.AnimateMove(_data.Direction);
    }

    public override void AnimateUndo()
    {
        Entity.AnimateMove(-_data.Direction, _data.PrevDirection);
    }
    
    public override void Undo()
    {
        Entity.Move(-_data.Direction, _data.PrevDirection);
    }

    public override void Redo()
    {
        Entity.Move(_data.Direction);
    }
}

public struct MoveEntityCommandData
{
    public readonly Vector2Int Direction;
    public readonly Vector2Int PrevDirection;

    public MoveEntityCommandData(Vector2Int direction, Vector2Int prevDirection)
    {
        PrevDirection = prevDirection;
        Direction = direction;
    }
}