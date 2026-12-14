using System;
using UnityEngine;

public class PlayerStateMachine
{
    public enum PlayerState
    {
        Normal,
        Aiming,
        Attacking,
        Interacting,
        Disabled
    }

    public PlayerState CurrentState { get; private set; }

    public event Action<PlayerState, PlayerState> OnStateChanged;

    public PlayerStateMachine(PlayerState initialState = PlayerState.Normal)
    {
        CurrentState = initialState;
    }

    /// <summary>
    /// Attempts to change the player's current state.
    /// Returns true if the transition was successful.
    /// </summary>
    public bool TrySetState(PlayerState newState)
    {
        if (CurrentState == newState)
            return true;

        if (!CanTransitionTo(newState))
            return false;

        PlayerState previousState = CurrentState;
        CurrentState = newState;

        OnStateChanged?.Invoke(previousState, CurrentState);

        return true;
    }

    /// <summary>
    /// Determines whether the player can transition
    /// from the current state to the requested state.
    /// </summary>
    private bool CanTransitionTo(PlayerState newState)
    {
        switch (CurrentState)
        {
            case PlayerState.Normal:
                return newState != PlayerState.Normal;

            case PlayerState.Aiming:
                return newState == PlayerState.Normal ||
                       newState == PlayerState.Attacking ||
                       newState == PlayerState.Disabled;

            case PlayerState.Attacking:
                return newState == PlayerState.Normal ||
                       newState == PlayerState.Disabled;

            case PlayerState.Interacting:
                return newState == PlayerState.Normal ||
                       newState == PlayerState.Disabled;

            case PlayerState.Disabled:
                return newState == PlayerState.Normal;

            default:
                return false;
        }
    }

    /// <summary>
    /// Returns true when the player is currently in the specified state.
    /// </summary>
    public bool IsInState(PlayerState state)
    {
        return CurrentState == state;
    }

    /// <summary>
    /// Returns true when the player is allowed to perform normal actions.
    /// </summary>
    public bool IsGameplayInputAllowed()
    {
        return CurrentState != PlayerState.Disabled;
    }

    /// <summary>
    /// Removes event listeners owned by this state machine.
    /// Useful when the object has a longer lifetime than its subscribers.
    /// </summary>
    public void ClearEvents()
    {
        OnStateChanged = null;
    }
}