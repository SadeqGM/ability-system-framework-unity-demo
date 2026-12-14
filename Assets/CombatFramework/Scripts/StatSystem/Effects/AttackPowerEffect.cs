using UnityEngine;

[CreateAssetMenu(fileName = "AttackPowerEffect", menuName = "Scriptable Objects/AttackPowerEffect")]
public class AttackPowerEffect : GameplayEffectDef
{

    public override void ApplyEffect(GameplayEffectContext effectContext)
    {
        //attack power += 10;
    }

    public override void DisableEffect(GameplayEffectContext effectContext)
    {
        //attack power -= 10;
    }
}

