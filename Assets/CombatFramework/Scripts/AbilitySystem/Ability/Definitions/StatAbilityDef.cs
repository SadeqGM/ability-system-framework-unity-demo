using UnityEngine;

[CreateAssetMenu(fileName = "StatAbility", menuName = "Scriptable Objects/StatAbility")]
public class StatAbilityDef : AbilityDefinition
{
    public float ShootDelay = .2f;
    public override AbilityInstance CreateAbilityInstance(IAbilityUser user)
    {
        return new StatAbility(this, user);
    }
}
