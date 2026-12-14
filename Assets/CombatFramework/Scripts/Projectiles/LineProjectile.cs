using System.Collections.Generic;
using UnityEngine;

public class LineProjectile : Projectile
{
    
    public override void Init(AbilityContext abilityContext, Vector3 dir, float dmg, float spd)
    {
        base.Init(abilityContext, dir, dmg, spd);

        Vector3 targetPoint = abilityContext.TargetPoint;
        Vector3 direction = targetPoint-transform.position;
        float scale = direction.magnitude;
        transform.rotation = Quaternion.LookRotation(direction);
        transform.localScale = new Vector3(1, 1, scale);

        HandleHits();
        CreateHitFX(abilityContext.TargetPoint);
    }

    protected override void Update()
    {
        //base.Update();


    }

    protected void HandleHits()
    {
        Collider[] hits = Physics.OverlapSphere(AbilityContext.TargetPoint, OverlapRadius, LayerMask);
        foreach (Collider col in hits)
        {
            if (col.gameObject == owner)
                continue;

            if (col.gameObject.TryGetComponent(out StatusController status))
            {
                List<StatusEffectData> effectData = AbilityContext.AbilityInstance.Definition.effectData;
                if (effectData != null && effectData.Count > 0)
                {
                    status.AddStatus(effectData);
                }
            }
        }
    }


}
