using UnityEngine;

public class AreaTargetingSystem : TargetingSystemBase
{

    public override void Update(float deltaTime)
    {
        Vector3 position = InputContext.WorldPoint;
        position.y = 0;
        AimTransform.position = position;
        CurrentTarget.SetTargetPosition (position);
    }

    protected override bool IsValidTarget()
    {
        return true;
    }
}
