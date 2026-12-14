using UnityEngine;

public class AbilityContext
{
    public AbilityInstance AbilityInstance { get; private set; }
    public IAbilityUser Caster { get; private set; }
    public GameObject TargetObject { get; private set; }
    public Vector3 TargetPoint { get; private set; }
    public Vector3 Direction { get; private set; }


    public AbilityContext()
    {

    }
    public AbilityContext(
        AbilityInstance abilityInstance,
        IAbilityUser caster,
        GameObject targetObject,
        Vector3 targetPoint,
        Vector3 direction)
    {
        AbilityInstance = abilityInstance;
        Caster = caster;
        TargetObject = targetObject;
        TargetPoint = targetPoint;
        Direction = direction;
    }
}
