using UnityEngine;

public abstract class TargetingSystemBase
{
    protected TargetingController TargetingController { get; private set; }

    public bool IsActive { get; private set; }

    public TargetingInputContext InputContext { get;  set; }
    public TargetContext CurrentTarget { get; private set; }

    public GameObject OwnerGameObject { get; private set; }

    public GameObject MainMarkPrefab;
    protected Transform AimTransform;
    public virtual void Initialize(GameObject owner, TargetingController targetingController,TargetingInputContext inputContext)
    {
        OwnerGameObject = owner;
        TargetingController = targetingController;
        InputContext = inputContext;
        CurrentTarget = new TargetContext();

        if (MainMarkPrefab == null) return;

        GameObject mark = GameObject.Instantiate(MainMarkPrefab);
        AimTransform = mark.transform;
    }

    public virtual void Update(float deltaTime)
    {
        //AimTransform.position = CurrentTarget.HitPoint;
    }

    public virtual bool StartTargeting()
    {
        if (IsActive)
            return false;

        CurrentTarget.Clear();

        IsActive = true;

        OnTargetingStarted();

        return true;
    }

    public virtual void StopTargeting()
    {
        if (!IsActive)
            return;

        IsActive = false;
        if (AimTransform!= null)
        {
            GameObject.Destroy(AimTransform.gameObject);
            AimTransform = null;
        }

        OnTargetingStopped();
    }

    public virtual bool ConfirmTarget()
    {
        if (!IsActive)
            return false;

        if (!IsValidTarget())
            return false;

        OnTargetConfirmed();

        //StopTargeting();
        
        return true;
    }

    public virtual void CancelTargeting()
    {
        if (!IsActive)
            return;

        CurrentTarget.Clear();

        OnTargetingCancelled();

        StopTargeting();
    }

    protected virtual bool IsValidTarget()
    {
        return CurrentTarget.HasTarget;
    }

    protected virtual void OnTargetingStarted()
    {
    }

    protected virtual void OnTargetingStopped()
    {
    }

    protected virtual void OnTargetConfirmed()
    {
    }

    protected virtual void OnTargetingCancelled()
    {
    }
}