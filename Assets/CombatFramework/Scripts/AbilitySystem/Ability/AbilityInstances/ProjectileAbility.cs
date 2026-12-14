using AndroidShooter;
using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using UnityEngine;

public class ProjectileAbility : AbilityInstance
{
    public ProjectileAbilityDef projectileAbilityDef;
    public ProjectileAbility(AbilityDefinition definition, IAbilityUser user) : base(definition, user)
    {
        projectileAbilityDef = (ProjectileAbilityDef)definition;
    }


    public override IEnumerator CoExecute(AbilityContext context)
    {
        yield return base.CoExecute(context);

        StartAnimation();

        context.Caster.SetRotation(context.Direction);
        yield return new WaitForSeconds(projectileAbilityDef.ShootDelay);

        
        CreateProjectile();
        CreateFX();


        yield return new WaitForSeconds(.1f);

        State = AbilityState.Finished;
        OnAbilityCompleted?.Invoke();
    }

    protected  void CreateProjectile()
    {
        if (projectileAbilityDef.ProjectilePrefab == null) return;

        var projectile = GameObject.Instantiate(
            projectileAbilityDef.ProjectilePrefab,
            abilityContext.Caster.CastPoint.position,
            abilityContext.Caster.CastPoint.rotation);

        Projectile prj = projectile.GetComponent<Projectile>();
        Debug.Log($"projectile speed : {projectileAbilityDef.speed}");

        prj.Init(abilityContext, abilityContext.Direction, 0, projectileAbilityDef.speed);
        prj.HitAreaEffect = projectileAbilityDef.HitAreaEffect;

    }

}
