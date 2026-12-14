using UnityEngine;

public class PlayerInputContext
{
    // Movement
    public Vector2 Movement { get; internal set; }

    // Looking / aiming
    public Vector2 Look { get; internal set; }
    public Vector3 AimPoint { get; internal set; }

    public GameObject AimObject { get; internal set; }

    public Vector2 MousePosition { get; internal set; }

    // Ability
    public bool AbilityConfirmPressed { get; internal set; }
    public bool AbilityConfirmSecondPressed { get; internal set; }
    public bool AbilityCancelPressed { get; internal set; }

    public bool AbilityPickPressedA { get; internal set; }
    public bool AbilityPickPressedB { get; internal set; }
    public bool[] AbilitySelect { get; internal set; }

    // General player actions
    public bool InteractPressed { get; internal set; }
    public bool JumpPressed { get; internal set; }

    public bool Sprint { get; internal set; }

    public void Reset()
    {
        Movement = Vector2.zero;
        Look = Vector2.zero;
        AimPoint = Vector2.zero;

        AbilitySelect = new bool[6];
        AbilityConfirmPressed = false;
        AbilityCancelPressed = false;

        InteractPressed = false;
        JumpPressed = false;
        AimObject = null;
    }
}