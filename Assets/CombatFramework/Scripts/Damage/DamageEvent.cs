using UnityEngine;

public class DamageEvent
{
    public float damage = 1;
    public Vector3 direction = Vector3.zero;
    public float factor = 1;
    public float damageForce = 0;
    public DamageEvent(float damage, Vector3 direction,float factor, float damageForce)
    {
        this.damage = damage;
        this.direction = direction;
        this.factor = factor;
        this.damageForce = damageForce;
    }
}
