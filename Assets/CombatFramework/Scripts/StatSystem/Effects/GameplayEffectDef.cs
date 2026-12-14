using UnityEngine;

public class GameplayEffectContext
{
    public GameObject sourceObject;
    public GameObject targetObject;
    public StatusEffectData effectData;
    public float amount;

    public GameplayEffectContext(GameObject sourceObject, GameObject targetObject, StatusEffectData effectData, float amount)
    {
        this.sourceObject = sourceObject;
        this.targetObject = targetObject;
        this.effectData = effectData;
        this.amount = amount;
    }
}

[CreateAssetMenu(fileName = "GameplayEffect", menuName = "Scriptable Objects/GameplayEffect")]
public class GameplayEffectDef : ScriptableObject
{
    [Header("Info")]
    public string EffectTitle = "Damage";
    [Header("Text Style")]
    public FloatingTextStyle textStyle;

    
    public virtual void ApplyEffect(GameplayEffectContext effectContext)
    {

    }

    public virtual void DisableEffect(GameplayEffectContext effectContext) 
    {

    }
}
