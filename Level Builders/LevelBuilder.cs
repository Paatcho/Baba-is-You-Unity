using UnityEngine;

public abstract class LevelBuilder : MonoBehaviour
{
    [SerializeField] protected GameManager gameManager;
    
    [SerializeField] protected EntityController entityPrefab;
    [SerializeField] protected TextController textPrefab;
    
    protected Level Level;
}