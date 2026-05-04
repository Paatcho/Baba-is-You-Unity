using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class EntityAnimator : MonoBehaviour, IWobbleListener
{
    private const int WobblePeriod = 3;
    private const int DirectionPeriod = 4;
    private const int MovePeriod = 4;

    [SerializeField] protected SpriteRenderer sr;

    [SerializeField] private float moveTime = 0.117f;
    [SerializeField] private float undoMoveTime = 0.15f;

    protected EntityData Data;
    private int _wobbleLength;
    private int _directionLength;
    private int _moveLength;

    private int _wobbleIndex;
    private int _moveIndex;
    private int _directionIndex;

    // Indexes are direction, see Tools DirectionToIndex method.
    private readonly bool[] _connections = new bool[DirectionPeriod];

    protected virtual Color ParticleColor => Data.color;

    public void Init(bool inEditor, Vector2Int startPosition, Vector2Int startDirection, EntityData data)
    {
        if (!inEditor)
        {
            AnimationManager.Instance.SubscribeToWobble(this);

            // Start with random wobble sprite to break repetitive tile patterns.
            _wobbleIndex = Random.Range(0, WobblePeriod);
        }

        UpdateSpriteData(startPosition, startDirection, data);
    }

    private void UpdateSpriteData(Vector2Int position, Vector2Int direction, EntityData data)
    {
        this.Data = data;
        sr.sortingOrder = this.Data.orderInLayer;

        UpdateColor();
        SetupAnimationLengths();
        ChangeDirection(direction);
        CheckConnections(position);
        UpdateSprite();
    }

    protected virtual void UpdateColor()
    {
        sr.color = Data.color;
    }

    private void SetupAnimationLengths()
    {
        _wobbleLength = Data.sprites.Length / WobblePeriod;
        _directionLength = Data.directed ? _wobbleLength / DirectionPeriod : 0;
        _moveLength = Data.moving ? _directionLength / MovePeriod : 0;
    }

    public void OnWobble()
    {
        ChangeWobble();
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        sr.sprite = Data.sprites[ComputeSpriteIndex()];
    }

    private int ComputeSpriteIndex()
    {
        int tilingIndex = Data.tiled ? ComputeTilingIndex() : 0;

        return _wobbleIndex * _wobbleLength +
               _directionIndex * _directionLength +
               _moveIndex * _moveLength +
               tilingIndex;
    }

    private void ChangeWobble()
    {
        _wobbleIndex = (_wobbleIndex + 1) % WobblePeriod;
    }

    private void ChangeMove(int increment)
    {
        _moveIndex = Tools.PosMod(_moveIndex + increment, MovePeriod);
    }

    private void ChangeDirection(Vector2Int direction)
    {
        int index = Tools.DirectionToIndex(direction);
        if (index == -1) return;
        _directionIndex = index;
    }

    public void AnimateMove(Transform entityTransform, Action onMoveCompleted, Vector2Int direction,
        Vector2Int? undoOrientation = null)
    {
        if (undoOrientation == null) // Animation is not part of an undo.
        {
            SpawnMoveParticle(direction);
            ChangeDirection(direction);
            ChangeMove(1);
        }
        else // Animation is part of an undo.
        {
            ChangeDirection(undoOrientation.Value);
            ChangeMove(-1);
        }

        UpdateSprite();

        Vector3 transformPosition = entityTransform.localPosition + new Vector3(direction.x, direction.y);
        entityTransform.DOLocalMove(transformPosition, undoOrientation.HasValue ? undoMoveTime : moveTime)
            .SetEase(Ease.OutSine)
            .OnComplete(onMoveCompleted.Invoke);
    }

    private void SpawnMoveParticle(Vector2Int direction)
    {
        ParticleManager.Instance.SpawnMoveParticle(transform.position, direction, ParticleColor);
    }

    public void SetVisible(bool value)
    {
        sr.enabled = value;
    }

    #region Tiling

    private int ComputeTilingIndex()
    {
        int index = 0;

        for (var i = 0; i < _connections.Length; i++)
        {
            if (_connections[i])
            {
                index += (int)Math.Pow(2, i);
            }
        }

        return index;
    }

    private void CheckConnections(Vector2Int position)
    {
        if (!Data || !Data.tiled) return;

        foreach (KeyValuePair<Vector2Int, int> entry in Tools.DirectionDict)
        {
            bool connection = false;

            List<EntityController> collidedEntities = GameManager.Instance.GetEntitiesAt(position + entry.Key);

            if (collidedEntities == null)
            {
                // Connection is out of bounds.
                connection = true;
            }
            else
            {
                foreach (EntityController entity in collidedEntities)
                {
                    if (entity.data == Data)
                    {
                        connection = true;
                        break;
                    }
                }
            }

            _connections[entry.Value] = connection;
        }
    }

    public void UpdateTiling(Vector2Int position)
    {
        if (!Data.tiled) return;

        CheckConnections(position);
        UpdateSprite();
    }

    #endregion
}