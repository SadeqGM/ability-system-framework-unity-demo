using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

[System.Serializable]
public class StatusEffectData
{
    public StatusEffectDef statusEffect;
    public float baseAmount = 1;
    public float baseOverTimeAmount = 1;
    public float duration=1;
    public float interval = 1;
}

[CreateAssetMenu(fileName = "StatusEffect", menuName = "Scriptable Objects/StatusEffect")]
public class StatusEffectDef : ScriptableObject
{
    [Header("Info")]
    public string StatusEffectTitle = "Damage";
    public List<string> EffectTags = new List<string>();

    [Header("FX")]
    public GameObject particlePrefab;

    [Header("Instant Effect")]
    public GameplayEffectDef instantEffect;
    [Header("Over Time Effect")]
    public GameplayEffectDef overTimeEffect;
    [Header("Buff Effect")]
    public GameplayEffectDef buffEffect;


    [Header("Text Style")]
    public FloatingTextStyle textStyle;
    public virtual StatusEffect CreateInstance()
    {
        return new StatusEffect();
    }
}
