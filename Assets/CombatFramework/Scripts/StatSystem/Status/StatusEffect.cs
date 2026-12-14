using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

public  class StatusEffect
{
    public bool IsActive = true;
    public HashSet<string> Tags = new();
    protected float timeRemaining;
    public float TimeRemaining { get { return timeRemaining; } }
    public StatusEffectDef Def;
    public StatusEffectData Data;
    public GameObject OwnerGameObject;
    public GameObject particleInstance;

    public Action<EffectApplyEvent> OnEffectApplied;

    protected float tickTimer;
    public virtual void OnApply() 
    {
        IsActive = true;
        timeRemaining = Data.duration;
        CreateFX();


        GameplayEffectContext effectContext = new GameplayEffectContext(null, OwnerGameObject, Data,Data.baseAmount);

        if (Def.instantEffect!=null)
        {
            Def.instantEffect.ApplyEffect(effectContext);
        }

        if (Def.buffEffect != null)
        {
            Def.buffEffect.ApplyEffect(effectContext);
        }
    }

    public virtual void OnRemove() 
    {
        IsActive = false;
        RemoveFX();

        GameplayEffectContext effectContext = new GameplayEffectContext(null, OwnerGameObject, Data,Data.baseAmount);
        if (Def.buffEffect != null)
        {
            Def.buffEffect.DisableEffect(effectContext);
        }
    }

    public virtual void Tick(float deltaTime)
    {
        if (!IsActive) return;
        timeRemaining -= deltaTime;

        if (timeRemaining <= 0)
        {
            OnRemove();
        }

        GameplayEffectContext effectContext = new GameplayEffectContext(null, OwnerGameObject, Data,Data.baseOverTimeAmount);
        if (Def.overTimeEffect != null)
        {
            tickTimer += deltaTime;
            if (tickTimer >= Data.interval)
            {
                tickTimer = 0;
                Def.overTimeEffect.ApplyEffect(effectContext);
            }
        }
    }

    public virtual void CreateFX()
    {
        if (Def.particlePrefab == null) return;

        StatusController statusController = OwnerGameObject.GetComponent<StatusController>();
        particleInstance =GameObject.Instantiate(Def.particlePrefab, statusController.FXPoint, false);
    }

    public virtual void RemoveFX()
    {
        if (particleInstance == null ) return;

        GameObject.Destroy(particleInstance);
    }

    public virtual void ApplyEffect()
    {

    }
}
