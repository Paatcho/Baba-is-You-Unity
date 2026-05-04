using UnityEngine;
using UnityEngine.Pool;

public class WinParticleFactory : ParticleFactory
{
    [SerializeField] private WinParticleEffect winParticlePrefab;

    private IObjectPool<WinParticleEffect> _pool;
    
    private void Awake()
    {
        _pool = new ObjectPool<WinParticleEffect>(
            createFunc: CreateMoveParticle,
            actionOnGet: OnGet,
            actionOnRelease: OnRelease,
            actionOnDestroy: OnDestroyParticle,
            maxSize: maxParticleCount
        );
    }
    
    public WinParticleEffect Spawn(EntityController entity)
    {
        WinParticleEffect particle = _pool.Get();
        
        particle.SetParent(entity);

        return particle;
    }

    public void ReleaseParticle(WinParticleEffect particle)
    {
        _pool.Release(particle);
    }

    private WinParticleEffect CreateMoveParticle()
    {
        WinParticleEffect moveParticle = Instantiate(winParticlePrefab, transform);
        moveParticle.gameObject.SetActive(false);
        return moveParticle; 
    }

    private void OnGet(WinParticleEffect ps) => ps.gameObject.SetActive(true);
    private void OnRelease(WinParticleEffect ps)
    {
        ps.transform.SetParent(transform);
        ps.gameObject.SetActive(false);
    }
    private void OnDestroyParticle(WinParticleEffect ps) { if (ps) Destroy(ps.gameObject); }
}