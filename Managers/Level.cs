using UnityEngine;

public class Level : MonoBehaviour
{
    public LevelData data;
    public SpriteRenderer background;
    public Transform entities;
    
    [SerializeField] private Transform cameraTransform;

    public bool IsValid()
    {
        return data && background && entities;
    }

    public void SetCameraPosition(Vector2 position)
    {
        cameraTransform.position = new Vector3(position.x, position.y, -10);
    }
}
