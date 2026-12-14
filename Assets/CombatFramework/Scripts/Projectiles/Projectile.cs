using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;
using UnityEngine.Splines;

public class Projectile : MonoBehaviour
{
    public float speed = 120f;
    public float lifeTime = 5f;

    [HideInInspector] public Vector3 direction;
    [HideInInspector] public GameObject owner;
    [HideInInspector] public AbilityContext AbilityContext;

    public LayerMask LayerMask;
    public float OverlapRadius = .4f;

    public GameObject HitAreaEffect;
    public GameObject HitFX;
    public virtual void Init(AbilityContext abilityContext, Vector3 dir, float dmg, float spd)
    {
        direction = dir.normalized;
        speed = spd;
        owner = abilityContext.Caster.GameObject;
        AbilityContext = abilityContext;
        Destroy(gameObject, lifeTime);
    }

    public virtual void Init(Vector3 dir, GameObject projectileOwner)
    {
        direction = dir.normalized;
        owner = projectileOwner;
        Destroy(gameObject, lifeTime);
    }

    protected virtual void Update()
    {
        UpdateMovement();
        GameObject hitObject = CheckHit();
        HandleHit(hitObject);
    }

    public virtual void UpdateMovement()
    {
        transform.position += direction * speed * Time.deltaTime;

        if (direction.sqrMagnitude <= .1f) return;
        transform.forward = direction;
    }

    public virtual GameObject CheckHit()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, OverlapRadius, LayerMask);
        foreach (Collider col in hits)
        {
            if (col.gameObject == owner)
                continue;

            return col.gameObject;
        }

        return null;
    }

    public virtual void HandleHit(GameObject hitObject)
    {
        if (hitObject == null
            || AbilityContext == null
            || AbilityContext.AbilityInstance == null) return;

       

        if (hitObject.TryGetComponent(out StatusController status))
        {
            List<StatusEffectData> effectData = AbilityContext.AbilityInstance.Definition.effectData;
            if (effectData != null && effectData.Count > 0)
            {
                status.AddStatus(effectData);
            }
        }

        CreateHitAreaEffect();
        CreateHitFX(transform.position);
        Destroy(gameObject);
    }


    public virtual void CreateHitFX(Vector3 position)
    {
        if (HitFX == null) return;
        GameObject instance = Instantiate(HitFX, position, Quaternion.identity);
        Destroy(instance, 5);
    }

    public virtual void CreateHitAreaEffect()
    {
        if (HitAreaEffect == null) return;
        GameObject instance = Instantiate(HitAreaEffect, transform.position, Quaternion.identity);

        AreaEffectBase area = instance.GetComponent<AreaEffectBase>();
        area.Init(AbilityContext);
        Destroy(instance, 5);
    }
}
