using UnityEngine;

public class CommandInvoker : MonoBehaviour
{
    // COMMAND PATTERN IMPLEMENTATION
    
    public static CommandInvoker Instance;

    private void Awake()
    {
        Instance = this;
    }
    
    public void CreateMoveCommand(EntityController entity, Vector2Int direction)
    {
        MoveEntityCommand moveEntityCommand = new MoveEntityCommand(entity, 
            new MoveEntityCommandData(direction, entity.Direction));
        GameManager.Instance.RegisterCommand(moveEntityCommand);
    }

    public void CreateDieCommand(EntityController entity)
    {
        DieEntityCommand dieEntityCommand = new DieEntityCommand(entity);
        GameManager.Instance.RegisterCommand(dieEntityCommand);
        entity.Die();
    }

    public void UndoCommand()
    {
        if (GameManager.Instance.IsPlaying) return;
        
        GameManager.Instance.UndoStep();
    }

    public void RedoCommand()
    {
        if (GameManager.Instance.IsPlaying) return;
        
        GameManager.Instance.RedoStep();
    }
}