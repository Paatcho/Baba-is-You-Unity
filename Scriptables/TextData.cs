using UnityEngine;

[CreateAssetMenu(fileName = "Text", menuName = "Data/Text")]
public class TextData : EntityData
{
    public Color inactiveColor = Color.white;
    
    [Header("Text parameters")]
    public TextType textType;
    public EntityData entity;
    public OperatorType operatorType;
    public PropertyType propertyType;
}

public enum TextType
{
    Noun,
    Operator,
    Property
}

public enum OperatorType
{
    None,
    Is,
    Makes
}

public enum PropertyType
{
    None,
    Push,
    Stop,
    Win,
    You,
    Defeat,
    Hot,
    Melt,
    Open,
    Shut,
    Sink
}