using System;
using System.Collections.Generic;
using System.Linq;
using UltimateArcadeShooter;
using UnityEngine;

public class EffectApplyEvent
{
    public GameObject TargetGameObject;
    public string EffectTitle = "DMG";
    public float EffectAmount = 0;
    public GameplayEffectDef EffectDef;
    public EffectApplyEvent(GameObject targetGameObject, string effectTitle, float effectAmount, GameplayEffectDef effectDef)
    {
        TargetGameObject = targetGameObject;
        EffectTitle = effectTitle;
        EffectAmount = effectAmount;
        EffectDef = effectDef;
    }
}

public class StatusController : MonoBehaviour
{
    public List<StatusEffect> activeEffects = new();

    public StatusEffectDef[] sampleStatusEffects;

    public Transform FXPoint;

    public Action<EffectApplyEvent> OnEffectApplied;


    public void AddStatus(List< StatusEffectData>  effectData)
    {
        if (effectData != null && effectData.Count > 0)
        {
            foreach (var eff in effectData)
            {
                StatusEffect effect = eff.statusEffect.CreateInstance();
                effect.OwnerGameObject = gameObject;
                effect.Data = eff;
                effect.Def = eff.statusEffect;
                AddStatus(effect);
            }
           
        }
       
    }
    public void AddStatus(StatusEffectDef def)
    {
        StatusEffect effect = def.CreateInstance();
        effect.OwnerGameObject = gameObject;
        AddStatus(effect);
    }
    public void AddStatus(StatusEffect effect)
    {
        CheckTags(effect);
        activeEffects.Add(effect);
        effect.OnApply();
        effect.OnEffectApplied += HandleEffectApplied;
    }

    void Update()
    {
        foreach (var effect in activeEffects)
        {
            effect.Tick(Time.deltaTime);
        }

        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (!activeEffects[i].IsActive)
            {
                activeEffects[i].OnEffectApplied -= HandleEffectApplied;
                activeEffects.RemoveAt(i--);
            }
        }


        //------test
        //if (Input.GetKeyDown(KeyCode.Alpha8))
        //{
        //    AddStatus(sampleStatusEffects[0]);
        //}
        //if (Input.GetKeyDown(KeyCode.Alpha9))
        //{
        //    AddStatus(sampleStatusEffects[1]);
        //}
    }

    public void HandleEffectApplied(EffectApplyEvent effectApplyEvent)
    {
        OnEffectApplied?.Invoke(effectApplyEvent);
    }

    public void CheckTags(StatusEffect newEffect)
    {
        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (newEffect.Def.EffectTags.Contains("Heal"))
            {
                if (activeEffects[i].Def.EffectTags.Contains("Bleed")
                    || activeEffects[i].Def.EffectTags.Contains("Fire")
                    || activeEffects[i].Def.EffectTags.Contains("Cold"))
                {
                    activeEffects[i].OnRemove();
                    activeEffects.RemoveAt(i--);
                }
            }
            else if (newEffect.Def.EffectTags.Contains("Cold"))
            {
                if (activeEffects[i].Def.EffectTags.Contains("Fire"))
                {
                    activeEffects[i].OnRemove();
                    activeEffects.RemoveAt(i--);
                }

            }
            else if (newEffect.Def.EffectTags.Contains("Fire"))
            {
                if (activeEffects[i].Def.EffectTags.Contains("Cold"))
                {
                    activeEffects[i].OnRemove();
                    activeEffects.RemoveAt(i--);
                }

            }
        }

    }
}