using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileAbility", menuName = "Scriptable Objects/ProjectileAbility")]
public class ProjectileAbilityDef : AbilityDefinition
{
    [Header("Projectile")]
    public GameObject ProjectilePrefab;
    public float ShootDelay = .2f;
    public float speed=20;

    [Header("Hit Effect")]
    public GameObject HitAreaEffect;
    public override AbilityInstance CreateAbilityInstance(IAbilityUser user)
    {
        return new ProjectileAbility(this, user);
    }
}
