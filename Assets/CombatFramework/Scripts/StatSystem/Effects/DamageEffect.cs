using UnityEngine;

public enum DamageType
{
    physics,
    cut,
    fire,
    ice,
    poison,
    magic
}

[CreateAssetMenu(fileName = "DamageEffect", menuName = "Scriptable Objects/DamageEffect")]
public class DamageEffect : GameplayEffectDef
{
    public DamageType damageType;

    public override void ApplyEffect(GameplayEffectContext effectContext)
    {
        if (effectContext.targetObject.TryGetComponent(out Health health))
        {
            health.TakeDamage(effectContext.amount, effectContext.sourceObject);

            EffectApplyEvent applyEvent = new EffectApplyEvent(
                effectContext.targetObject,
                "",
                effectContext.amount,
                this);
            GameEventsSystem.RaiseEffectAppliedOnObject(applyEvent);
        }
    }
}
