using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using UnityEngine;

public class AreaAbility : AbilityInstance
{
    public AreaAbilityDef Def;
    public AreaAbility(AbilityDefinition definition, IAbilityUser user) : base(definition, user)
    {
        Def = (AreaAbilityDef)definition;
    }

    public override IEnumerator CoExecute(AbilityContext context)
    {
        yield return base.CoExecute(context);

        StartAnimation();

        yield return new WaitForSeconds(Def.ShootDelay);

        CreateArea();
        CreateFX();

        yield return new WaitForSeconds(.1f);

        State = AbilityState.Finished;
        OnAbilityCompleted?.Invoke();
    }

    protected virtual void CreateArea()
    {
        if (Def.AreaPrefab == null) return;

        var areaObj = GameObject.Instantiate(
           Def.AreaPrefab,
            abilityContext.TargetPoint,
            abilityContext.Caster.Transform.rotation);

        AreaEffectBase area = areaObj.GetComponent<AreaEffectBase>();

        area.Init(abilityContext);
    }

    
}
