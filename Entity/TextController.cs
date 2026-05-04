using System;
using System.Collections.Generic;
using UnityEngine;

public class TextController : EntityController
{
    private TextData TextData => data as TextData;

    public bool Active
    {
        set => ((TextAnimator)animator).SetColorActive(value);
    }

    public override void Init(bool inEditor)
    {
        base.Init(inEditor);

        // TEXT IS PUSH is an implicit rule.
        AddState(new PushState(this));
    }

    public override void Move(Vector2Int direction, Vector2Int? undoOrientation = null)
    {
        base.Move(direction, undoOrientation);

        RuleManager.Instance.OnTextMoved(this);
    }

    public void CheckRuleStart()
    {
        if (TextData.textType != TextType.Noun) return; // Rule must start by a noun.

        Rule rule = new()
        {
            Texts = new List<TextController>()
        };

        // Rules can be read (and thus created) from left to right and from up to down.
        CheckForRule(Vector2Int.right, rule, TextType.Noun);
        CheckForRule(Vector2Int.down, rule, TextType.Noun);
    }

    private void CheckForRule(Vector2Int direction, Rule rule, TextType rulePosition)
    {
        if (TextData.textType != rulePosition &&
            !(rulePosition == TextType.Property && TextData.textType == TextType.Noun)) return;

        rule.Texts.Add(this);

        TextType nextTextType;

        switch (rulePosition)
        {
            case TextType.Noun:
                nextTextType = TextType.Operator;
                rule.Entity = TextData.entity;
                break;
            case TextType.Operator:
                nextTextType = TextType.Property;
                rule.Operator = TextData.operatorType;
                break;
            case TextType.Property:
                switch (TextData.textType)
                {
                    case TextType.Property:
                        rule.Property = TextData.propertyType;
                        OnRuleCompleted(rule);
                        break;
                    case TextType.Noun:
                        rule.TransferEntity = TextData.entity;
                        OnRuleCompleted(rule);
                        break;
                    case TextType.Operator:
                    default:
                        throw new ArgumentOutOfRangeException();
                }
                
                return; // Rule was completed and sent to rule manager, stop here.
            default:
                throw new ArgumentOutOfRangeException();
        }

        List<EntityController> collidedEntities = GameManager.Instance.GetEntitiesAt(Position + direction);

        if (collidedEntities == null) return;

        foreach (EntityController entity in collidedEntities)
        {
            if (entity is TextController text)
            {
                text.CheckForRule(direction, rule, nextTextType);
            }
        }
    }

    private void OnRuleCompleted(Rule rule)
    {
        if (RuleManager.Instance) RuleManager.Instance.AddRule(rule);
    }
}