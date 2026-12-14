using UnityEngine;

public class SingleTargetingSystem : TargetingSystemBase
{

    // Update is called once per frame
    public override void Update(float deltaTime)
    {
        Vector3 position = InputContext.WorldPoint;
       

        if (!IsValidTarget())
        {
            AimTransform.gameObject.SetActive(false);
            CurrentTarget.SetTargetPosition(InputContext.WorldPoint);
            
        }
        else
        {
            AimTransform.gameObject.SetActive(true);
            AimTransform.position = InputContext.TargetObject.transform.position;
            AimTransform.rotation = Quaternion.identity;
            CurrentTarget.SetTargetPosition(GetTargetPosition());
        }
    }

    protected override bool IsValidTarget()
    {
        if (CurrentTarget == null) return false;

        if (InputContext.TargetObject == null) return false;


        TargetableObject targetableObject = InputContext.TargetObject.GetComponent<TargetableObject>();
        if (targetableObject == null ) return false;   

        if (!targetableObject.IsAbilityTarget) return false;

        return true;
    }

    Vector3 GetTargetPosition()
    {
        TargetableObject targetableObject = InputContext.TargetObject.GetComponent<TargetableObject>();
        return targetableObject.TargetPoint.position;
    }
}
