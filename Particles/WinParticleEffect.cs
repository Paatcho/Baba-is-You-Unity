using UnityEngine;

public class WinParticleEffect : MonoBehaviour, IParticleEffect
{
    public void SetParent(EntityController entity)
    {
        transform.position = entity.transform.position;
        transform.SetParent(entity.transform);
    }
}