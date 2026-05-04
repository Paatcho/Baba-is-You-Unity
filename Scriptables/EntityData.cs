using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "Entity", menuName = "Data/Entity")]
public class EntityData : Tile
{
    [Header("Entity Data")]
    public Sprite[] sprites;
    public bool directed;
    public bool moving;
    public bool tiled;
    public int orderInLayer;
    public string symbol;
}
