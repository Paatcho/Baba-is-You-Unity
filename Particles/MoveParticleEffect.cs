using UnityEngine;

public class MoveParticleEffect : MonoBehaviour, IParticleEffect
{
    [SerializeField] private ParticleSystem ps;
    
    public void Play(Vector3 position, Quaternion rotation, Color color)
    {
        transform.position = position;
        transform.rotation = rotation;
        var particleMain = ps.main;
        particleMain.startColor = color;
    }
}