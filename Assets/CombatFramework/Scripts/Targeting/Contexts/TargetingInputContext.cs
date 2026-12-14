using UnityEngine;

public class TargetingInputContext
{
    public Vector3 WorldPoint;
    public Vector3 Direction;
    public GameObject TargetObject;

    public TargetingInputContext(Vector3 worldPoint,Vector3 direction, GameObject targetObject)
    {
        this.WorldPoint = worldPoint;
        this.Direction = direction;
        this.TargetObject = targetObject;
    }

    public TargetingInputContext() 
    {
        this.WorldPoint = Vector3.zero;
        this.Direction = Vector3.forward;
        this.TargetObject = null;
    }

}
