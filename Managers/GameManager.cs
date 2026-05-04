using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Array representing the entities present in the level. Each cell is a list of entity controllers because
    // multiple entities can occupy the same space.
    public List<EntityController>[,] Entities { get; private set; }
    
    [SerializeField] private Menu menu;
    [SerializeField] private bool validateCheck;

    private Level _level;
    private RectInt _bounds;
    private LevelStepManager _stepManager;
    private List<Rule> _rules;
    private readonly List<EntityController> _you = new();
    private readonly List<EntityController> _subStepMovingEntities = new();
    private readonly List<EntityController> _stepTransferredEntities = new();
    private readonly List<EntityController> _undoTransferredEntities = new();
    private readonly List<EntityController> _entitiesToAdd = new();
    private readonly List<EntityController> _entitiesToRemove = new();

    public bool IsPlaying => _stepManager.IsPlaying;

    private void OnValidate()
    {
        Tools.DrawDebugBounds(_bounds);
        Instance = this;
        Init(true);
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Init(false);
    }

    private void Init(bool inEditor)
    {
        Level sceneLevel = GetLevel();

        if (inEditor)
        {
            _level = sceneLevel;
        }
        else
        {
            _level = sceneLevel == null ? Instantiate(GameProgress.Instance.nextLevel, transform) : sceneLevel;
        }
        
        if (!_level || !_level.IsValid()) return;
        
        _stepManager = new LevelStepManager();
        InitBounds();
        
        Entities = new List<EntityController>[_bounds.size.x, _bounds.size.y];
        
        menu.SetLevel(_level.data);

        // Init array with empty lists.
        for (var x = 0; x < Entities.GetLength(0); x++)
        for (var y = 0; y < Entities.GetLength(1); y++)
        {
            Entities[x, y] = new List<EntityController>();
        }

        List<EntityController> entitiesToInit = new();

        foreach (Transform entityTransform in _level.entities)
        {
            Vector2Int entityPosition = GetPositionInBounds(entityTransform.position);
            EntityController entity = entityTransform.GetComponent<EntityController>();

            if (entity)
            {
                if (IsInBounds(GetPositionInBounds(entity.transform.position)))
                {
                    entity.Position = entityPosition;
                    Entities[entity.Position.x, entity.Position.y].Add(entity);
                    entitiesToInit.Add(entity);
                }
                else
                {
                    Debug.LogWarning($"Entity {entityTransform.name} isn't in bounds.");
                }
            }
            else
            {
                Debug.LogWarning($"GameObject {entityTransform.name} isn't an entity.");
            }
        }

        foreach (EntityController entity in entitiesToInit)
        {
            entity.Init(inEditor);
        }
        
        if (!inEditor)
        {
            CheckCreatedRules();
            RuleManager.Instance.RefreshRules(false);
        }
    }

    private void InitBounds()
    {
        _bounds = new RectInt(
            (int)Math.Ceiling(_level.background.bounds.min.x), 
            (int)Math.Ceiling(_level.background.bounds.min.y), 
            (int)Math.Round(_level.background.bounds.size.x), 
            (int)Math.Round(_level.background.bounds.size.y)
            );
    }
    
    public Level GetLevel()
    {
        return GetComponentInChildren<Level>();
    }

    public void Restart()
    {
        SceneManager.LoadScene("Level");
    }
    
    public void Win()
    {
        GameProgress.Instance.nextLevel = _level.data.nextLevel;
        GameProgress.Instance.LoadNextLevel();
    }
    
    public void OnInput(Vector2Int input)
    {
        _stepManager.OnStepStart();
        
        TryMoveYouEntities(input);
        
        _stepManager.OnStepEnd(false);
    }

    #region Entities and States

    private void TryMoveYouEntities(Vector2Int input)
    {
        foreach (EntityController entity in _you)
        {
            if (entity.CanMove(input))
            {
                entity.RegisterMove(input);
            }
        }
        
        ClearSubStepMovingEntities();
    }

    public void AddEntityToSubStepMoving(EntityController entity)
    {
        _subStepMovingEntities.Add(entity);
    }

    private void ClearSubStepMovingEntities()
    {
        foreach (EntityController entity in _subStepMovingEntities)
        {
            entity.OnSubStepMovingCompleted();
        }
        
        _subStepMovingEntities.Clear();
    }

    public void OnEntityMove(EntityController entity, Vector2Int prevPosition, Vector2Int nextPosition)
    {
        _stepManager.OnEntityAnimationStart(entity);
        
        bool removed = Entities[prevPosition.x, prevPosition.y].Remove(entity);

        if (removed)
        {
            Entities[nextPosition.x, nextPosition.y].Add(entity);
        }
    }

    public List<EntityController> GetEntitiesAt(Vector2Int position)
    {
        return IsInBounds(position) ? new List<EntityController>(Entities[position.x, position.y]) : null;
    }

    public void RegisterAddEntity(EntityController entity)
    {
        _entitiesToAdd.Add(entity);
    }

    public void RegisterRemoveEntity(EntityController entity)
    {
        _entitiesToRemove.Add(entity);
    }

    public void AddRegisteredEntities()
    {
        foreach (EntityController entity in _entitiesToAdd)
        {
            Entities[entity.Position.x, entity.Position.y].Add(entity);
        }
        
        _entitiesToAdd.Clear();
    }

    public void RemoveRegisteredEntities()
    {
        foreach (EntityController entity in _entitiesToRemove)
        {
            Entities[entity.Position.x, entity.Position.y].Remove(entity);
        }
        
        _entitiesToRemove.Clear();
    }

    public void UpdateEntityTiling()
    {
        for (var x = 0; x < Entities.GetLength(0); x++)
        for (var y = 0; y < Entities.GetLength(1); y++)
        {
            var entities = Entities[x, y];
            foreach (EntityController entity in entities)
            {
                entity.UpdateTiling(new Vector2Int(x, y));
            }
        }
    }

    public bool IsStatePresentAt<TState>(Vector2Int position) where TState : EntityState
    {
        List<EntityController> overlapEntities = GetEntitiesAt(position);
        
        foreach (EntityController entity in overlapEntities)
        {
            if (entity.HasState<TState>())
            {
                return true;
            }
        }

        return false;
    }
    
    #endregion

    #region Rules
    
    public void CheckCreatedRules()
    {
        foreach (List<EntityController> entities in Entities)
        {
            foreach (EntityController entity in entities)
            {
                if (entity is TextController text)
                {
                    text.CheckRuleStart();
                }
            }
        }
    }

    public void AddYouEntity(EntityController entity)
    {
        _you.Add(entity);
    }

    public void RemoveYouEntity(EntityController entity)
    {
        _you.Remove(entity);
    }

    public void TransferEntitiesData(EntityData from, EntityData to)
    {
        foreach (List<EntityController> entities in Entities)
        {
            foreach (EntityController entity in entities)
            {
                if (entity.data == from)
                {
                    if (entity.TransferData(to, false))
                    {
                        RegisterCommand(new TransferEntityCommand(from, entity));
                        _stepTransferredEntities.Add(entity);
                    }
                }
            }
        }
    }
    
    public void ClearStepTransferredEntities()
    {
        foreach (EntityController entity in _stepTransferredEntities)
        {
            entity.OnTransferCompleted();
        }
        
        _stepTransferredEntities.Clear();
    }

    public void AddToUndoTransferredEntities(EntityController entity)
    {
        _undoTransferredEntities.Add(entity);
    }

    public void ClearUndoTransferredEntities()
    {
        foreach (EntityController entity in _undoTransferredEntities)
        {
            entity.AnimateTransfer(true);
        }
        
        _undoTransferredEntities.Clear();
    }
    
    #endregion

    #region Bounds

    private Vector2Int GetPositionInBounds(Vector3 position)
    {
        return new Vector2Int((int)(position.x - _bounds.min.x), (int)(position.y - _bounds.min.y));
    }

    private bool IsInBounds(Vector2Int boundsPos)
    {
        return boundsPos.x >= 0 && boundsPos.x < _bounds.size.x && boundsPos.y >= 0 && boundsPos.y < _bounds.size.y;
    }

    #endregion

    #region Step Manager

    public void RegisterCommand(ICommand entityCommand) => _stepManager.AddCommand(entityCommand);

    
    public void OnEntityAnimationEnd(EntityController entityController)
    {
        _stepManager.OnEntityAnimationEnd(entityController);
    }

    public void UndoStep() => _stepManager.UndoStep();

    public void RedoStep() => _stepManager.RedoStep();

    #endregion
}