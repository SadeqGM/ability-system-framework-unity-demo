using UnityEngine;


[CreateAssetMenu(fileName = "HealEffect", menuName = "Scriptable Objects/HealEffect")]
public class HealEffect : GameplayEffectDef
{
    public override void ApplyEffect(GameplayEffectContext effectContext)
    {
        if (effectContext.targetObject.TryGetComponent(out Health health))
        {
            health.ApplyHeal(effectContext.amount);

            EffectApplyEvent applyEvent = new EffectApplyEvent(
                effectContext.targetObject,
                "",
                effectContext.amount,
                this);
            GameEventsSystem.RaiseEffectAppliedOnObject(applyEvent);
        }
    }
}
