using UnityEngine;

public class TargetingController : MonoBehaviour
{
    [SerializeField] private TargetingSystemBase defaultTargetingSystem;

    private TargetingSystemBase targetingSystem;
    private TargetingDefinition targetingDefinition;
    public TargetingSystemBase CurrentTargetingSystem =>
        targetingSystem;

    protected TargetingInputContext inputContext;
    public TargetingInputContext CurrentInputContext =>
        inputContext;

    public TargetContext CurrentTargetContext =>
        targetingSystem != null
            ? targetingSystem.CurrentTarget
            : null;

    public bool IsTargeting =>
        targetingSystem != null &&
        targetingSystem.IsActive;

    public TargetContext defaultTargetContext;

    private void Awake()
    {

        inputContext = new TargetingInputContext();
    }

    public void UpdateInput(TargetingInputContext targetingInput)
    {
        inputContext = targetingInput;

        defaultTargetContext=new TargetContext();
        defaultTargetContext.SetTarget(inputContext.TargetObject,inputContext.WorldPoint);
        defaultTargetContext.SetFromToDirection(gameObject.transform.position, inputContext.WorldPoint);

        if (targetingSystem == null) return;
        targetingSystem.InputContext = targetingInput;
    }

    public TargetContext GetSelfTarget()
    {
        TargetContext selfTarget = new TargetContext();
        selfTarget.SetTarget(gameObject, gameObject.transform.transform.position  );
        return selfTarget;
    }

    private void Update()
    {
        if (targetingSystem == null) return;
        targetingSystem.Update(Time.deltaTime);
    }

    public void CreateTargetingSystem()
    {
        if (targetingDefinition == null) return;

        StopTargeting();
        targetingSystem = targetingDefinition.CreateTargetingInstance();
        targetingSystem.Initialize(gameObject,this,inputContext);
    }

    public bool StartTargeting(AbilityDefinition AbilityDefinition)
    {
        targetingDefinition = AbilityDefinition.targetingDefinition;
        if (targetingDefinition == null) return false;

        CreateTargetingSystem();

        return targetingSystem.StartTargeting();
    }

    public bool ConfirmTarget()
    {
        if (!IsTargeting)
            return false;

        return targetingSystem.ConfirmTarget();
    }

    public void CancelTargeting()
    {
        if (!IsTargeting)
            return;

        targetingSystem.CancelTargeting();
        targetingSystem = null;
    }

    public void StopTargeting()
    {
        if (targetingSystem == null)
            return;

        targetingSystem.StopTargeting();
        targetingSystem = null;
    }

    public TargetContext GetFastTarget()
    {
        Vector3 finalTargetPoint = inputContext.WorldPoint;
        TargetableObject targetableObject = inputContext.TargetObject.GetComponent<TargetableObject>();
        if (targetableObject != null)
        {
            finalTargetPoint=targetableObject.TargetPoint.position;
        }

        TargetContext targetContext = new TargetContext();
        targetContext.SetTarget(
            inputContext.TargetObject,
            finalTargetPoint,
            inputContext.Direction,
            finalTargetPoint,
            inputContext.Direction
             );
        return targetContext;
    }

    private void OnDestroy()
    {
        if (targetingSystem != null)
        {
            targetingSystem.StopTargeting();
        }
    }
}