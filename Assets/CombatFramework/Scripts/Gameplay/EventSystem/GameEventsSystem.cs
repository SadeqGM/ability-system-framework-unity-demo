using System;
using UltimateArcadeShooter;
using UnityEngine;


public static class GameEventsSystem
{

    public static  Action<DamageEvent> OnPlayerDamaged;
    public static Action OnPlayerDead;
    public static Action<int> OnWaveComplete;
    public static Action OnPlayerWeaponFired;
    public static Action<float> OnPlayerHealthChanged;
    public static Action<PlayerCharacter> OnPlayerCharacterStarted;

    public static Action<AbilityManager> OnAbilityInitialized;
    public static Action<AbilityManager> OnPlayeAbilityUpdate;

    public static Action<int> OnPlayeSelectAbility;
    
    public static Action<EffectApplyEvent> OnEffectAppliedOnObject;
    public static void CallPlayerDamaged(DamageEvent damage)
    {
        OnPlayerDamaged?.Invoke(damage);
    }

    public static void CallPlayerDead()
    {
        OnPlayerDead?.Invoke();
    }

    public static void CallWaveComplete(int waveNum)
    {
        OnWaveComplete?.Invoke(waveNum);
    }

    public static void CallWeaponFired()
    {
        OnPlayerWeaponFired?.Invoke();
    }

    public static void RaisePlayerCharacterStarted(PlayerCharacter playerCharacter)
    {
        OnPlayerCharacterStarted?.Invoke(playerCharacter);
    }

    public static void RaiseAbilityInitialized(AbilityManager AbilityManager)
    {
        OnAbilityInitialized?.Invoke(AbilityManager);
    }
    public static void RaisePlayeAbilityUpdate(AbilityManager AbilityManager)
    {
        OnPlayeAbilityUpdate?.Invoke(AbilityManager);
    }


    public static void RaisePlayeSelectAbility(int ability)
    {
        OnPlayeSelectAbility?.Invoke(ability);
    }

    public static void RaiseEffectAppliedOnObject(EffectApplyEvent effectApplyEvent)
    {
        OnEffectAppliedOnObject?.Invoke(effectApplyEvent);
    }

    public static event Action<string> OnShowHint;
    public static event Action OnHideHint;

    public static void ShowHint(string hint)
    {
        OnShowHint?.Invoke(hint);
    }

    public static void HideHint()
    {
        OnHideHint?.Invoke();
    }
}
