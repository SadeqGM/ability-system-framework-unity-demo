using UnityEngine;

[CreateAssetMenu(fileName = "AreaAbility", menuName = "Scriptable Objects/AreaAbility")]
public class AreaAbilityDef : AbilityDefinition
{
    [Header("Area")]
    public GameObject AreaPrefab;
    public float ShootDelay = .2f;
    public override AbilityInstance CreateAbilityInstance(IAbilityUser user)
    {
        return new AreaAbility(this, user);
    }
}
