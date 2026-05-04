using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    private Vector2Int _buffer;

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying && _buffer != Vector2Int.zero)
        {
            GameManager.Instance.OnInput(_buffer);
            _buffer = Vector2Int.zero;
        }
    }

    #region Move Inputs
    
    public void OnMoveUp()
    {
        OnMove(Vector2Int.up);
    }
    
    public void OnMoveDown()
    {
        OnMove(Vector2Int.down);
    }
    
    public void OnMoveLeft()
    {
        OnMove(Vector2Int.left);
    }
    
    public void OnMoveRight()
    {
        OnMove(Vector2Int.right);
    }
    
    public void OnMove(Vector2Int direction)
    {
        if (GameManager.Instance.IsPlaying)
        {
            _buffer = direction;
            return;
        }
        
        GameManager.Instance.OnInput(direction);
    }
    
    #endregion

    public void OnUndo()
    {
        CommandInvoker.Instance.UndoCommand();
    }

    public void OnRedo()
    {
        CommandInvoker.Instance.RedoCommand();
    }

    public void OnRestart()
    {
        GameManager.Instance.Restart();
    }
}
