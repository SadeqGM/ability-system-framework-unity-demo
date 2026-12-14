public class PlayerContext
{
    public PlayerInput Input { get; }

    public PlayerStateMachine StateMachine { get; }

    public AbilityManager Abilities { get; }

    public AbilityController AbilityController { get; }

    public TargetingController Targeting { get; }

    public AbilityExecutor AbilityExecutor { get; }


    public PlayerContext(
        PlayerInput input,
        PlayerStateMachine stateMachine,
        AbilityManager abilities,
        AbilityController abilityController,
        TargetingController targeting,
        AbilityExecutor abilityExecutor)
    {
        Input = input;
        StateMachine = stateMachine;
        Abilities = abilities;
        AbilityController = abilityController;
        Targeting = targeting;
        AbilityExecutor = abilityExecutor;
    }

    public void Dispose()
    {
        StateMachine?.ClearEvents();
    }
}