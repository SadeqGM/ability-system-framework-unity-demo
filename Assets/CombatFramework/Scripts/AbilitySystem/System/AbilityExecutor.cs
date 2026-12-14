using System;
using System.Collections;
using UnityEngine;

public class AbilityExecutor : MonoBehaviour
{
    private AbilityInstance currentAbility;
    private TargetContext currentTarget;
    private PlayerContext playerContext;
    private bool isExecuting;

    public event Action AbilityExecuteStarted;
    public event Action AbilityCompleted;

    public AbilityInstance CurrentAbility =>
        currentAbility;

    public TargetContext CurrentTarget =>
        currentTarget;

    public bool IsExecuting =>
        isExecuting;

    public void Initialize(PlayerContext context)
    {
        playerContext = context;
    }

    public AbilityUseResult TryExecute(
        AbilityInstance ability,
        TargetContext targetContext = null)
    {
        Debug.Log($"Attempt Execute Ability {ability.Definition.displayName}");

        if (ability == null)
            return AbilityUseResult.failed;

        if (isExecuting)
            return AbilityUseResult.failed;

        if (!ability.CanActivate())
            return AbilityUseResult.failed;

        currentAbility = ability;
        currentTarget = targetContext;

        isExecuting = true;

        ExecuteAbility();

        return AbilityUseResult.execute;
    }

    private void ExecuteAbility()
    {
        if (currentAbility == null)
        {
            Complete();
            return;
        }



        AbilityContext abilityContext =
            new AbilityContext(
                currentAbility,
                currentAbility.Owner,
                currentTarget.Target,
                currentTarget.Position,
                currentTarget.Direction
            );

        StartCoroutine(CoExecuteAbility(abilityContext));
        

        AbilityExecuteStarted?.Invoke();
        currentAbility.OnAbilityCompleted += Complete;
    }

    IEnumerator CoExecuteAbility( AbilityContext abilityContext)
    {
        yield return StartCoroutine(currentAbility.CoExecute(abilityContext));
    }

    public void Cancel()
    {
        if (!isExecuting)
            return;

        currentAbility?.Cancel();

        Complete();
    }

    private void Complete()
    {
        currentAbility.OnAbilityCompleted -= Complete;

        currentAbility = null;
        currentTarget = null;

        isExecuting = false;
        AbilityCompleted?.Invoke();
    }
}