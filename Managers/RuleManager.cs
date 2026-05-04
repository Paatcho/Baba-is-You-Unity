using System;
using System.Collections.Generic;
using Unity.Properties;
using UnityEngine;

public class RuleManager : MonoBehaviour
{
    public static RuleManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    private class RuleSet
    {
        public readonly HashSet<Rule> Rules = new();
        public readonly List<Rule> RulesToRemove = new();
        public readonly List<Rule> RulesToAdd = new();
    }

    private readonly RuleSet _stateRuleSet = new();
    private readonly RuleSet _transferRuleSet = new();
    
    public void AddRule(Rule rule)
    {
        if (rule.IsPropertyRule)
        {
            _stateRuleSet.RulesToAdd.Add(rule);
        }
        else
        {
            _transferRuleSet.RulesToAdd.Add(rule);
        }
    }

    // Remove rule if one text that composed it moved.
    public void OnTextMoved(TextController text)
    {
        CheckTextMovedInRuleSet(text, _stateRuleSet);
        CheckTextMovedInRuleSet(text, _transferRuleSet);
    }
    
    // Check to transfer entities according to transfer rules.
    private void TransferEntitiesData()
    {
        foreach (Rule rule in _transferRuleSet.Rules)
        {
            GameManager.Instance.TransferEntitiesData(rule.Entity, rule.TransferEntity);
        }
    }

    private void CheckTextMovedInRuleSet(TextController text, RuleSet ruleSet)
    {
        foreach (Rule rule in ruleSet.Rules)
        {
            if (rule.Texts.Contains(text))
            {
                ruleSet.RulesToRemove.Add(rule);
            }
        }
    }

    public void RefreshRules(bool transfer)
    {
        UnapplyRules(_stateRuleSet);
        UnapplyRules(_transferRuleSet);
        ApplyRules(_stateRuleSet);
        ApplyRules(_transferRuleSet);
        if (transfer) TransferEntitiesData();
    }
    
    private void UnapplyRules(RuleSet ruleSet)
    {
        foreach (Rule rule in ruleSet.RulesToRemove)
        {
            if (ruleSet.Rules.Remove(rule))
            {
                rule.SetTextsActive(false);
                
                if (!rule.TransferEntity)
                {
                    SetPropertyRule(rule, false);
                }
            }
        }
        
        ruleSet.RulesToRemove.Clear();
    }

    private void ApplyRules(RuleSet ruleSet)
    {
        foreach (var rule in ruleSet.RulesToAdd)
        {
            if (ruleSet.Rules.Add(rule))
            {
                rule.SetTextsActive(true);
                
                if (!rule.TransferEntity)
                {
                    SetPropertyRule(rule, true);
                }
            }
        }
        
        ruleSet.RulesToAdd.Clear();
    }

    private void SetPropertyRule(Rule rule, bool value)
    {
        foreach (List<EntityController> entities in GameManager.Instance.Entities)
        {
            foreach (EntityController entity in entities)
            {
                if (entity.data == rule.Entity)
                {
                    if (value)
                    {
                        entity.AddState(PropertyToEntityState(rule.Property, entity));
                    }
                    else
                    {
                        entity.RemoveState(PropertyToEntityStateType(rule.Property));
                    }
                }
            }
        }
    }

    public void SetStatesAfterTransfer(EntityController entity)
    {
        foreach (Rule rule in _stateRuleSet.Rules)
        {
            if (rule.Entity == entity.data)
            {
                entity.AddState(PropertyToEntityState(rule.Property, entity));
            }
        }
    }

    private EntityState PropertyToEntityState(PropertyType property, EntityController entity)
    {
        return property switch
        {
            PropertyType.Push => new PushState(entity),
            PropertyType.Stop => new StopState(entity),
            PropertyType.Win => new WinState(entity),
            PropertyType.You => new YouState(entity),
            PropertyType.Defeat => new DefeatState(entity),
            PropertyType.Hot => new HotState(entity),
            PropertyType.Melt => new MeltState(entity),
            PropertyType.Open => new OpenState(entity),
            PropertyType.Shut => new ShutState(entity),
            PropertyType.Sink => new SinkState(entity),
            _ => throw new ArgumentOutOfRangeException(nameof(property), property, null)
        };
    }

    private Type PropertyToEntityStateType(PropertyType property)
    {
        return property switch
        {
            PropertyType.Push => typeof(PushState),
            PropertyType.Stop => typeof(StopState),
            PropertyType.Win => typeof(WinState),
            PropertyType.You => typeof(YouState),
            PropertyType.Defeat => typeof(DefeatState),
            PropertyType.Hot => typeof(HotState),
            PropertyType.Melt => typeof(MeltState),
            PropertyType.Open => typeof(OpenState),
            PropertyType.Shut => typeof(ShutState),
            PropertyType.Sink => typeof(SinkState),
            _ => throw new ArgumentOutOfRangeException(nameof(property), property, null)
        };
    }
}