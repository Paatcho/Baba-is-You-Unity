using UnityEngine;

public class ParticleManager : MonoBehaviour
{
    // FACTORY PATTERN IMPLEMENTATION
    
    public static ParticleManager Instance { get; private set; }

    [SerializeField] private MoveParticleFactory moveParticleFactory;
    [SerializeField] private WinParticleFactory winParticleFactory;
    
    private void Awake()
    {
        Instance = this;
    }

    public void SpawnMoveParticle(Vector2 position, Vector2Int direction, Color color)
    {
        moveParticleFactory.Spawn(position, direction, color);
    }

    public WinParticleEffect SpawnWinParticle(EntityController entity)
    {
        return winParticleFactory.Spawn(entity);
    }

    public void ReleaseWinParticle(WinParticleEffect particle)
    {
        winParticleFactory.ReleaseParticle(particle);
    }
}