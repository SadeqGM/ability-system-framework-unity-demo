using Unity.Behavior;
using UnityEngine.TextCore.Text;

public class SlowStatus : StatusEffect
{

    public SlowStatus()
    {

    }

    public override void OnApply()
    {
        base.OnApply();

        CharacterStats stat = OwnerGameObject.GetComponent<CharacterStats>();

        if (stat == null) return;

        //stat.MoveSpeed.AddModifier(Def.amount);

        if (OwnerGameObject.TryGetComponent(out BehaviorGraphAgent agent))
        {
            agent.BlackboardReference.SetVariableValue("MoveSpeed", stat.MoveSpeed.Value);
            agent.Restart();
        }
       
        
    }

    public override void OnRemove()
    {
        base.OnRemove();
        CharacterStats stat = OwnerGameObject.GetComponent<CharacterStats>();
        //stat.MoveSpeed.RemoveModifier(Def.amount);

        if (OwnerGameObject.TryGetComponent(out BehaviorGraphAgent agent))
        {
            agent.BlackboardReference.SetVariableValue("MoveSpeed", stat.MoveSpeed.Value);
            agent.Restart();
        }
    }
}
