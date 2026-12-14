using UnityEngine;


public class AbilityController : MonoBehaviour
{
    [SerializeField] private AbilityManager abilityManager;
    [SerializeField] private TargetingController targetingController;
    [SerializeField] private AbilityExecutor abilityExecutor;

    private PlayerContext  playerContext;

    private int selectedAbilityIndex = -1;

    public int SelectedAbilityIndex =>
        selectedAbilityIndex;

  

    public void Initialize(PlayerContext context)
    {
        playerContext = context;
    }

    private void Update()
    {

    }

    private void Start()
    {
        SelectAbility(0);
    }

    public bool TryInstantAbility(int index)
    {
        if (abilityManager == null) return false;

        if (index < 0 ||
            index >= abilityManager.Abilities.Count)
            return false;

        AbilityInstance ability =abilityManager.GetAbility(index);

        if (ability == null || ability.Definition.targetingType != TargetingType.Instant) return false;


        selectedAbilityIndex = index;
        TryUseSelectedAbility();
        return true;

    }

    public AbilityUseResult SelectAbility(int index)
    {
        if (abilityManager == null)
            return AbilityUseResult.failed;

        if (index < 0 ||
            index >= abilityManager.Abilities.Count)
            return AbilityUseResult.failed;

        selectedAbilityIndex = index;

        AbilityInstance ability =
           abilityManager.GetAbility(selectedAbilityIndex);

        AbilityDefinition definition =
       ability.Definition;

        if (definition.targetingType == TargetingType.Default
            || definition.targetingType == TargetingType.Instant)
        {
            return AbilityUseResult.readyToUse;
        }

        return AbilityUseResult.selected;
    }

    public AbilityUseResult TryUseSelectedAbility()
    {
        return TryUseAbility(selectedAbilityIndex);
    }

    public AbilityUseResult TryUseAbility(int index)
    {
        if (abilityManager == null ||
            abilityExecutor == null)
            return AbilityUseResult.failed;

        AbilityInstance ability =
            abilityManager.GetAbility(index);

        if (ability == null)
            return AbilityUseResult.failed;

        if (!ability.CanActivate())
            return AbilityUseResult.failed;


        AbilityDefinition definition =
            ability.Definition;

        if (definition.targetingType == TargetingType.Default)
        {
            TargetContext targetContext =
           targetingController.CurrentTargetContext;

            return abilityExecutor.TryExecute(
                ability,
                targetContext);
        }
        else if (definition.targetingType == TargetingType.Instant)
        {
            TargetContext targetContext = new TargetContext();
            targetContext.SetTarget(
                gameObject,
                transform.position,
                transform.forward,
                transform.position,
                transform.forward);

            // ability doesn't have targeting 
            return abilityExecutor.TryExecute(
                ability,
                targetContext);
        }

        // check if ability needs targeting
        if (definition.targetingDefinition != null) 
        {
            if (targetingController == null)
                return AbilityUseResult.failed;

            if (!targetingController.StartTargeting(definition))
                return AbilityUseResult.failed;

            // Targeting will be confirmed separately.
            return AbilityUseResult.targeting;
        }

        return AbilityUseResult.failed;
    }

    public AbilityUseResult ConfirmTargetAndExecute()
    {
        if (targetingController == null ||
            abilityExecutor == null)
            return  AbilityUseResult.failed;

        AbilityInstance ability =
            abilityManager.GetAbility(
                selectedAbilityIndex);

        if (ability == null)
            return AbilityUseResult.failed;

        AbilityDefinition definition =
            ability.Definition;

        if (definition.targetingType == TargetingType.Default)
        {
            TargetContext targetContext =
           targetingController.defaultTargetContext;

            return abilityExecutor.TryExecute(
                ability,
                targetContext);
        }
        else if (definition.targetingType == TargetingType.Instant)
        {
            TargetContext targetContext = targetingController.GetSelfTarget();

            // ability doesn't have targeting 
            return abilityExecutor.TryExecute(
                ability,
                targetContext);
        }

        return AbilityUseResult.failed;
    }

    public AbilityUseResult FastExecute()
    {
        if (targetingController == null ||
           abilityExecutor == null)
            return AbilityUseResult.failed;

        AbilityInstance ability =
            abilityManager.GetAbility(
                selectedAbilityIndex);

        if (ability == null)
            return AbilityUseResult.failed;

        Debug.Log($"Attempt Execute Ability 2");

        TargetContext targetContext = targetingController.GetFastTarget();

        return abilityExecutor.TryExecute(
            ability,
            targetContext);
    }

    public void CancelAbility()
    {
        targetingController?.CancelTargeting();
        abilityExecutor?.Cancel();
    }


}