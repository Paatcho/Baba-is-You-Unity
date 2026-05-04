using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Data/Level")]
public class LevelData : ScriptableObject
{
    public int number;
    public string title;
    public Level nextLevel;
}
