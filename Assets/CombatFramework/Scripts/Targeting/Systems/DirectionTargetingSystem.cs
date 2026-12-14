using UnityEngine;

public class DirectionTargetingSystem : TargetingSystemBase
{

    public override void Update(float deltaTime)
    {
        Vector3 position = InputContext.WorldPoint;
        position.y = 0;

        Vector3 center = OwnerGameObject.transform.position;

        Vector3 direction = InputContext.Direction;
        direction.y = 0;

        AimTransform.position = center;
        AimTransform.forward = direction;

        CurrentTarget.SetTargetPosition (position);
        CurrentTarget.SetDirection(direction);
    }

    protected override bool IsValidTarget()
    {
        return true;
    }
}
