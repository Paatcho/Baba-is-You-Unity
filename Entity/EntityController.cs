using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class EntityController : MonoBehaviour
{
    public EntityData data;
    [field: SerializeField] public Vector2Int StartDirection { get; set; }

    [SerializeField] protected EntityAnimator animator;
    [SerializeField] private float transferAnimationTime;

    private readonly List<EntityState> _states = new();
    private bool _subStepMoving = false;
    private bool _stepTransferred = false;
    private bool _dead;

    public Vector2Int Position { get; set; }
    public Vector2Int Direction { get; private set; }

    public void InitData(EntityData startData)
    {
        data = startData;
    }
    
    public virtual void Init(bool inEditor)
    {
        Direction = StartDirection;
        animator.Init(inEditor, Position, StartDirection, data);
        name = data.name;
    }

    #region States

    public void AddState(EntityState state)
    {
        state.OnStateAdded();

        for (int i = 0; i < _states.Count; i++)
        {
            if (state.Priority <= _states[i].Priority)
            {
                _states.Insert(i, state);
                return;
            }
        }

        _states.Add(state);
    }

    public void RemoveState(Type stateType)
    {
        EntityState stateToRemove = null;

        foreach (EntityState state in _states)
        {
            if (state.GetType() == stateType)
            {
                stateToRemove = state;
                break;
            }
        }

        if (stateToRemove != null)
        {
            stateToRemove.OnStateRemoved();
            _states.Remove(stateToRemove);
        }
    }

    // CHAIN OF RESPONSIBILITY PATTERN IMPLEMENTATION
    
    private bool CollisionCheck(Vector2Int direction, EntityController other)
    {
        if (_subStepMoving) return true;

        foreach (var state in _states)
        {
            if (state is CollisionState collisionState)
            {
                if (collisionState.Priority != 0)
                {
                    return collisionState.CanCollide(direction, other);
                }

                collisionState.CanCollide(direction, other);
            }
        }

        return true;
    }

    private void CollisionEnter(Vector2Int direction, EntityController other)
    {
        if (_subStepMoving) return;

        foreach (var state in _states)
        {
            if (state is CollisionState collisionState)
            {
                if (collisionState.Priority != 0)
                {
                    collisionState.OnCollision(direction, other);
                    return;
                }

                collisionState.OnCollision(direction, other);
            }
        }
    }
    
    public bool HasState<TState>() where TState : EntityState
    {
        return GetState<TState>() != null;
    }
    
    public TState GetState<TState>() where TState : EntityState
    {
        foreach (EntityState state in _states)
        {
            if (state is TState typedState)
            {
                return typedState;
            }
        }

        return null;
    }

    #endregion

    #region Movement

    // Returns true if the entity can move. False otherwise.
    public bool CanMove(Vector2Int direction)
    {
        if (_subStepMoving || _dead) return false;

        List<EntityController> overlappedEntities = GameManager.Instance.GetEntitiesAt(Position + direction);

        if (overlappedEntities == null) return false;

        bool canMove = true;

        foreach (var entity in overlappedEntities)
        {
            if (!entity.CollisionCheck(direction, this))
            {
                canMove = false;
                break;
            }
        }

        return canMove;
    }

    public void RegisterMove(Vector2Int direction)
    {
        List<EntityController> overlappedEntities = GameManager.Instance.GetEntitiesAt(Position + direction);

        foreach (EntityController entity in overlappedEntities)
        {
            entity.CollisionEnter(direction, this);
        }

        _subStepMoving = true;
        GameManager.Instance.AddEntityToSubStepMoving(this);
        CommandInvoker.Instance.CreateMoveCommand(this, direction);
        Move(direction);
    }

    public virtual void Move(Vector2Int direction, Vector2Int? undoOrientation = null)
    {
        Vector2Int nextPosition = Position + direction;

        GameManager.Instance.OnEntityMove(this, Position, nextPosition);

        Position = nextPosition;
        Direction = undoOrientation ?? direction;
    }

    public void AnimateMove(Vector2Int direction, Vector2Int? undoOrientation = null)
    {
        animator.AnimateMove(transform, OnAnimationCompleted, direction, undoOrientation);
    }

    private void OnAnimationCompleted()
    {
        GameManager.Instance.OnEntityAnimationEnd(this);
    }

    public void OnSubStepMovingCompleted()
    {
        _subStepMoving = false;
    }

    public void OnTransferCompleted()
    {
        _stepTransferred = false;
        AnimateTransfer(false);
    }

    #endregion

    #region Death

    public void Die()
    {
        _dead = true;
        GameManager.Instance.RegisterRemoveEntity(this);
        animator.SetVisible(false);
    }

    public void Revive()
    {
        _dead = false;
        GameManager.Instance.RegisterAddEntity(this);
        animator.SetVisible(true);
    }
    
    #endregion
    
    #region Transfer
    
    // Happens when an entity receives new data via a transfer rule. (Example: BABA IS WALL)
    public bool TransferData(EntityData newData, bool undo)
    {
        if (_stepTransferred) return false;

        data = newData;
        if (!undo) _stepTransferred = true;

        foreach (EntityState state in _states)
        {
            state.OnStateRemoved();
        }

        _states.Clear();

        RuleManager.Instance.SetStatesAfterTransfer(this);

        return true;
    }

    public void AnimateTransfer(bool undo)
    {
        AnimationManager.Instance.UnsubscribeFromWobble(animator);
        EntityAnimator newAnimator = Instantiate(animator, transform);
        newAnimator.Init(false, Position, Direction, data);

        if (undo)
        {
            SwitchToNewAnimator(newAnimator);
        }
        else
        {
            newAnimator.transform.localScale = new Vector3(1f, 0f, 1f);

            newAnimator.transform.DOScaleY(1f, transferAnimationTime);
            animator.transform.DOScaleY(0f, transferAnimationTime)
                .OnComplete(() =>
                {
                    SwitchToNewAnimator(newAnimator);
                });
        }
    }
    
    private void SwitchToNewAnimator(EntityAnimator newAnimator)
    {
        Destroy(animator.gameObject);
        animator = newAnimator;
    }
    
    #endregion
    
    public void UpdateTiling(Vector2Int position) => animator.UpdateTiling(position);
}