using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatAbility : AbilityInstance
{
    public StatAbilityDef Def;
    public StatAbility(AbilityDefinition definition, IAbilityUser user) : base(definition, user)
    {
        Def = (StatAbilityDef)definition;
    }


    public override IEnumerator CoExecute(AbilityContext context)
    {
        yield return base.CoExecute(context);

        StartAnimation();

        yield return new WaitForSeconds(Def.ShootDelay);


        CreateStat();
        CreateFX();


        yield return new WaitForSeconds(.1f);

        State = AbilityState.Finished;
        OnAbilityCompleted?.Invoke();
    }

    protected virtual void CreateStat()
    {
        GameObject target = abilityContext.TargetObject;

        if (target == null) return;

        if (target.TryGetComponent(out StatusController status))
        {
            List<StatusEffectData> effectData = abilityContext.AbilityInstance.Definition.effectData;
            if (effectData != null && effectData.Count > 0)
            {
                status.AddStatus(effectData);
            }
        }
    }

}
