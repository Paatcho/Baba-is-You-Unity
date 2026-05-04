using System.Collections.Generic;
using UnityEngine;

public class LevelStepManager
{
    private LevelStep _currentStep = new();
    private readonly List<EntityController> _movingEntities = new();

    private readonly Stack<LevelStep> _undoStack = new();
    private readonly Stack<LevelStep> _redoStack = new();

    public void AddCommand(ICommand command)
    { 
        _currentStep.AddCommand(command);
    }

    public void UndoStep()
    {
        if (_undoStack.Count == 0) return;

        _currentStep = _undoStack.Pop();
        _currentStep.Undo();
        
        OnStepEnd(true);
    }

    public void RedoStep()
    {
        if (_redoStack.Count == 0) return;

        _currentStep = _redoStack.Pop();
        _currentStep.Redo();
        
        OnStepEnd(false);
    }

    #region Playing

    public void OnStepStart()
    {
        ClearRedoStack();
    }
    
    public void OnStepEnd(bool undo)
    {
        GameManager.Instance.CheckCreatedRules();
        RuleManager.Instance.RefreshRules(!undo);
        GameManager.Instance.AddRegisteredEntities();
        GameManager.Instance.RemoveRegisteredEntities();
        GameManager.Instance.ClearStepTransferredEntities();
        GameManager.Instance.ClearUndoTransferredEntities();

        if (!_currentStep.IsEmpty())
        {
            RegisterStep(undo);
        }
        
        GameManager.Instance.UpdateEntityTiling();
    }

    private void RegisterStep(bool undo)
    {
        if (undo)
        {
            _currentStep.AnimateUndo();
            _redoStack.Push(_currentStep);
        }
        else
        {
            _currentStep.Animate();
            _undoStack.Push(_currentStep);
        }
        
        _currentStep = new LevelStep();
    }

    public void OnEntityAnimationStart(EntityController entity)
    {
        _movingEntities.Add(entity);
    }
    
    public void OnEntityAnimationEnd(EntityController entity)
    {
        _movingEntities.Remove(entity);
    }

    private void ClearRedoStack()
    {
        _redoStack.Clear();
    }

    public bool IsPlaying => _movingEntities.Count > 0;

    #endregion
}

public class LevelStep
{
    // All commands that happened during this step.
    private readonly List<ICommand> _commands = new();

    public bool IsEmpty()
    {
        return _commands.Count == 0;
    }
    
    public void AddCommand(ICommand command)
    {
        _commands.Add(command);
    }

    public void Animate()
    {
        foreach (ICommand command in _commands)
        {
            command.Animate();
        }
    }

    public void AnimateUndo()
    {
        foreach (ICommand command in _commands)
        {
            command.AnimateUndo();
        }
    }
    
    public void Undo()
    {
        foreach (ICommand command in _commands)
        {
            command.Undo();
        }
    }

    public void Redo()
    {
        foreach (ICommand command in _commands)
        {
            command.Redo();
        }
    }
}