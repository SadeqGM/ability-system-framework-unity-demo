using UnityEngine;

[CreateAssetMenu(fileName = "MultiProjectileAbility", menuName = "Scriptable Objects/MultiProjectileAbility")]
public class MultiProjectileAbilityDef : AbilityDefinition
{
    [Header("Projectile")]
    public GameObject ProjectilePrefab;
    public float ShootDelay = .2f;
    public float speed = 20;
    public int Count = 1;
    public float SpreadAngle = 20;
    public override AbilityInstance CreateAbilityInstance(IAbilityUser user)
    {
        return new MultiProjectileAbility(this, user);
    }
}
