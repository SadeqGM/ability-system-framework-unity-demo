using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "AbilityDefinition", menuName = "Scriptable Objects/AbilityDefinition")]
public class AbilityDefinition : ScriptableObject
{
    public virtual AbilityInstance CreateAbilityInstance(IAbilityUser user)
    {
        return new AbilityInstance(this, user);
    }


    [Header("Identity")]
    public string abilityId;
    public string displayName;
    public Sprite icon;

    [Header("Timing")]
    public float cooldown = 1f;

    [Header("Targeting")]
    public TargetingType targetingType = TargetingType.Instant;
    public TargetingDefinition targetingDefinition;

    [Header("Effects")]
    public List<StatusEffectData> effectData = new List<StatusEffectData>();

    [Header("Animation")]
    public string MainAnimationState = "attack-1";

    [Header("FX")]
    public GameObject MainFXPrefab;
    public SpawnLocation location;
    public bool AttackToTarget = false;

    [Header("Refrences")]
    public GameObject pickupPrefab;
}
