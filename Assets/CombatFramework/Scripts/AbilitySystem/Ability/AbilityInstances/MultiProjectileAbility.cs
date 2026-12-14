using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class MultiProjectileAbility : AbilityInstance
{
    public MultiProjectileAbilityDef Def;
    public MultiProjectileAbility(AbilityDefinition definition, IAbilityUser user) : base(definition, user)
    {
        Def = (MultiProjectileAbilityDef)definition;
    }

   

    public override IEnumerator CoExecute(AbilityContext context)
    {
        yield return base.CoExecute(context);

        StartAnimation();

        yield return new WaitForSeconds(Def.ShootDelay);


        CreateProjectile();
        CreateFX();


        yield return new WaitForSeconds(.5f);

        State = AbilityState.Finished;
        OnAbilityCompleted?.Invoke();
    }

    protected  void CreateProjectile()
    {
        if (Def.ProjectilePrefab == null) return;

        float startAngle = -1 * ((Def.Count - 1) * Def.SpreadAngle) / 2f;

        for (int i = 0; i < Def.Count; i++)
        {
            var projectile = GameObject.Instantiate(
                Def.ProjectilePrefab,
                abilityContext.Caster.CastPoint.position,
                abilityContext.Caster.CastPoint.rotation);

            Projectile prj = projectile.GetComponent<Projectile>();
            Vector3 direction = abilityContext.Direction;
            direction = Quaternion.Euler(0, startAngle+i*Def.SpreadAngle, 0) * direction;
            prj.Init(abilityContext, direction, 0, Def.speed);
        }
    }
}
