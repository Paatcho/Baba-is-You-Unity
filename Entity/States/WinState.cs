using System.Collections.Generic;
using UnityEngine;

public class WinState : CollisionState
{
    private WinParticleEffect _particles;
    
    public WinState(EntityController entity, int priority = 0) : base(entity, priority)
    {
    }

    public override void OnStateAdded()
    {
        base.OnStateAdded();

        _particles = ParticleManager.Instance.SpawnWinParticle(Entity);

        if (GameManager.Instance.IsStatePresentAt<YouState>(Entity.Position))
        {
            GameManager.Instance.Win();
        }
    }

    public override void OnStateRemoved()
    {
        base.OnStateRemoved();

        ParticleManager.Instance.ReleaseWinParticle(_particles);
    }

    public override bool CanCollide(Vector2Int direction, EntityController other)
    {
        return true;
    }

    public override void OnCollision(Vector2Int direction, EntityController other)
    {
        if (other.HasState<YouState>())
        {
            GameManager.Instance.Win();
        }
    }
}