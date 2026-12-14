using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using UnityEngine;

public class AbilityInstance : IAbility
{
    public AbilityDefinition Definition { get; }
    public IAbilityUser Owner { get; private set; }
    public float CooldownRemaining { get; private set; }

    public bool IsOnCooldown => CooldownRemaining > 0f;

    public Sprite Icon => Definition.icon;

    public float CooldownDuration => Definition.cooldown;

    public float RemainingCooldown => CooldownRemaining;

    public AbilityState State = AbilityState.Inactive;
    public AbilityContext abilityContext = null;

    public  Action OnAbilityCompleted;

    

    public AbilityInstance(AbilityDefinition definition, IAbilityUser user)
    {
        Definition = definition;
        Owner = user;
    }

    public virtual bool CanActivate()
    {
        if (Definition == null)
            return false;

        if (IsOnCooldown)
            return false;

        return true;
    }


    public virtual IEnumerator CoExecute(AbilityContext context)
    {
        if (Definition == null)
            yield break;

        abilityContext = context;
        State = AbilityState.Performing;

        StartCooldown();
        yield return null;
    }

    //{
    //await UniTask.Delay(
    //    TimeSpan.FromSeconds(.5f));

    //runningActions.Clear();
    //State = AbilityStates.Finished;
    //OnAbilityCompleted?.Invoke();
    //}
    public virtual void Cancel()
    {
    }
    public virtual void Update(float deltaTime)
    {
        UpdateCoolDown(deltaTime);
    }

    private void StartCooldown()
    {
        CooldownRemaining = CooldownDuration;
    }

    void UpdateCoolDown(float deltaTime)
    {
        if (CooldownRemaining <= 0f)
        {
            CooldownRemaining = 0;
            return;
        }

        CooldownRemaining -= deltaTime;
    }

    protected virtual void StartAnimation()
    {
        if (Owner==null || Owner.Animation==null) return;

        Owner.Animation.CrossFade(Definition.MainAnimationState);
    }

    protected virtual void CreateFX()
    {
        if (Definition.MainFXPrefab == null
            || abilityContext == null) return;

        Vector3 pos = abilityContext.TargetPoint;
        Quaternion rot = Quaternion.identity;

        switch (Definition.location)
        {
            case SpawnLocation.Caster:
                pos = abilityContext.Caster.GameObject.transform.position;
                break;

            case SpawnLocation.TargetObject:
                if (abilityContext.TargetObject != null)
                    pos = abilityContext.TargetObject.transform.position;
                break;

            case SpawnLocation.TargetPoint:
                pos = abilityContext.TargetPoint;
                break;

            case SpawnLocation.CastPoint:
                pos = abilityContext.Caster.CastPoint.position;
                rot = abilityContext.Caster.CastPoint.rotation;
                break;
        }

        GameObject eff = GameObject.Instantiate(Definition.MainFXPrefab, pos, rot);

        if (Definition.AttackToTarget)
        {
            if (Definition.location == SpawnLocation.Caster)
                eff.transform.SetParent(abilityContext.Caster.GameObject.transform, true);
            else if (Definition.location == SpawnLocation.CastPoint)
                eff.transform.SetParent(abilityContext.Caster.CastPoint.transform, true);
        }
    }
}
