using System;
using System.Collections.Generic;

public struct Rule : IEquatable<Rule>
{
    public EntityData Entity;
    public OperatorType Operator;
    public PropertyType Property;
    public EntityData TransferEntity;

    public List<TextController> Texts;
    
    public bool IsPropertyRule => TransferEntity == null;

    public void SetTextsActive(bool value)
    {
        foreach (TextController text in Texts)
        {
            text.Active = value;
        }
    }
    
    public bool Equals(Rule other)
    {
        return Texts[0] == other.Texts[0] && Texts[1] == other.Texts[1] && Texts[2] == other.Texts[2];
    }

    public override bool Equals(object obj)
    {
        return obj is Rule other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Entity, TransferEntity, Operator, Property);
    }
}