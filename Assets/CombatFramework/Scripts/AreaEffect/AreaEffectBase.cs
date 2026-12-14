using System.Collections.Generic;
using UnityEngine;

public class AreaEffectBase : MonoBehaviour
{
    public float radius=5;
    public LayerMask layerMask;
    public float lifeTime = 5f;

    public List<StatusEffectDef> statusEffects;
    [HideInInspector] public GameObject owner;

    [HideInInspector] public AbilityContext abilityContext;

    public virtual void Init(AbilityContext abilityContext)
    {
        owner = abilityContext.Caster.GameObject;
        this.abilityContext = abilityContext;
        Destroy(gameObject, lifeTime);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Execute();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Execute()
    {
        Collider[] hits = GetHits();
        ApplyEffect(hits);
    }

    Collider[] GetHits()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            radius,
            layerMask
        );

        return hits;
    }

    void ApplyEffect(Collider[] hits)
    {
        foreach (var hit in hits)
        {
            HandleHit(hit.gameObject);
        }
    }

    void HandleHit(GameObject target)
    {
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
