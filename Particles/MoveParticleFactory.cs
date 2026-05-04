using UnityEngine;
using UnityEngine.Pool;
using System.Collections;

public class MoveParticleFactory : ParticleFactory
{
    [SerializeField] private MoveParticleEffect moveParticlePrefab;
    [SerializeField] private float returnTime = 0.5f;

    private IObjectPool<MoveParticleEffect> _pool;
    
    private void Awake()
    {
        _pool = new ObjectPool<MoveParticleEffect>(
            createFunc: CreateMoveParticle,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyParticle,
            maxSize: maxParticleCount
        );
    }
    
    public void Spawn(Vector2 position, Vector2Int direction, Color color)
    {
        Vector2 spawnPosition = position + Tools.Pixel2ToVector2(0, -5);
        Quaternion spawnRotation = Quaternion.LookRotation(-(Vector2)direction, Vector3.back);
        
        MoveParticleEffect particle = _pool.Get();
        
        particle.Play(spawnPosition, spawnRotation, color);
        
        StartCoroutine(ReturnAfter(particle, returnTime));
    }

    private MoveParticleEffect CreateMoveParticle()
    {
        MoveParticleEffect moveParticle = Instantiate(moveParticlePrefab, transform);
        moveParticle.gameObject.SetActive(false);
        return moveParticle; 
    }

    private void OnGet(MoveParticleEffect ps) => ps.gameObject.SetActive(true);
    private void OnRelease(MoveParticleEffect ps) => ps.gameObject.SetActive(false);
    private void OnDestroyParticle(MoveParticleEffect ps) { if (ps) Destroy(ps.gameObject); }
    
    private IEnumerator ReturnAfter(MoveParticleEffect ps, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        _pool.Release(ps);
    }
}
