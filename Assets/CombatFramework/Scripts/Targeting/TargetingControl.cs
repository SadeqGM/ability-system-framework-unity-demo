using UnityEngine;
using System;
using UltimateArcadeShooter;

public struct AbilityTargetData
{
    public AbilityTargetData(Vector3 point)
    {
        this.point = point;
        this.direction = Vector3.forward;
        this.target = null;
    }

    public AbilityTargetData(GameObject target)
    {
        this.point = target.transform.position;
        this.direction = Vector3.forward;
        this.target = target;
    }

    public Vector3 point;
    public Vector3 direction;
    public GameObject target;
}

public class TargetingContext
{

    public Vector3 WorldMousePosition;
    public GameObject TargetObject;
    public bool IsConfirmPressed;
    public bool IsCancelPressed;

    public GameObject AimIndicator;
}

public class TargetingControl : MonoBehaviour
{
   
}
