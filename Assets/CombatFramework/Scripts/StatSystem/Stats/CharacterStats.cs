using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    public Stat MoveSpeed = new Stat();
    public Stat AttackPower = new Stat();

    public float BaseMoveSpeed = 10;
    public float BaseAttackPower = 2;
    private void Start()
    {
        MoveSpeed.BaseValue = BaseMoveSpeed;
        AttackPower.BaseValue = BaseAttackPower;
    }
}
