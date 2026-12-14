using UnityEngine;

public interface IAbility
{
    Sprite Icon { get; }

    bool IsOnCooldown { get; }

    float CooldownDuration { get; }

    float RemainingCooldown { get; }
}