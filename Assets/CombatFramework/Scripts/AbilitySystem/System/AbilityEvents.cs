using System;

public static class AbilityEvents
{
    public static event Action<AbilityInstance> OnAbilityActivated;
    public static event Action<AbilityInstance> OnAbilityStarted;
    public static event Action<AbilityInstance> OnAbilityExecuted;
    public static event Action<AbilityInstance, string> OnAbilityFailed;
    public static event Action<AbilityInstance, float> OnAbilityCooldownStarted;

    public static void RaiseAbilityActivated(AbilityInstance ability)
        => OnAbilityActivated?.Invoke(ability);
    public static void RaiseAbilityStarted(AbilityInstance ability)
        => OnAbilityStarted?.Invoke(ability);

    public static void RaiseAbilityExecuted(AbilityInstance ability)
        => OnAbilityExecuted?.Invoke(ability);

    public static void RaiseAbilityFailed(AbilityInstance ability, string reason)
        => OnAbilityFailed?.Invoke(ability, reason);

    public static void RaiseAbilityCooldownStarted(AbilityInstance ability, float duration)
        => OnAbilityCooldownStarted?.Invoke(ability, duration);
}
