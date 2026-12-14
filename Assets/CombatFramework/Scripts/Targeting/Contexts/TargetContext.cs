using UnityEngine;

public class TargetContext
{
    public GameObject Target { get; private set; }

    public Collider TargetCollider { get; private set; }

    public Vector3 Position { get; private set; }

    public Vector3 Direction { get; private set; }

    public Vector3 HitPoint { get; private set; }

    public Vector3 HitNormal { get; private set; }

    public bool HasTarget { get; private set; }

    public void SetTarget(
        GameObject target,
        Vector3 position,
        Vector3 direction,
        Vector3 hitPoint,
        Vector3 hitNormal,
        Collider targetCollider = null)
    {
        Target = target;
        TargetCollider = targetCollider;

        Position = position;
        Direction = direction;

        HitPoint = hitPoint;
        HitNormal = hitNormal;

        HasTarget = true;
    }

    public void SetTarget(GameObject target,Vector3 position)
    {
        this.Target = target;
        this.Position = position;
    }

    public void SetTargetPosition(Vector3 position)
    {
        Position = position;
    }


    public void SetFromToDirection(Vector3 fromPosition,Vector3 toPosition)
    {
        Vector3 direction = toPosition - fromPosition;
        direction.y = 0;
        Direction = direction.normalized;
    }
    public void SetDirection(Vector3 direction)
    {
        Direction = direction;
    }

    public void Clear()
    {
        Target = null;
        TargetCollider = null;

        Position = Vector3.zero;
        Direction = Vector3.zero;
        HitPoint = Vector3.zero;
        HitNormal = Vector3.zero;

        HasTarget = false;
    }
}