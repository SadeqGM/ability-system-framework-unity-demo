using UnityEngine;

public interface IAbilityUser
{
    Transform Transform { get; }
    GameObject GameObject { get; }
    Transform CastPoint { get; }

    AnimationControl Animation { get; }

    AbilityManager Abilities { get; }
    AbilityController AbilityController { get; }
    TargetingController Targeting { get; }
    AbilityExecutor Executor { get; }


    void SetRotation(Vector3 direction);
    void OnAbilityStarted(AbilityInstance ability);
    void OnAbilityExecuted(AbilityInstance ability);
    void OnAbilityFailed(AbilityInstance ability, string reason);
}
