using UnityEngine;

[CreateAssetMenu(fileName = "DirectionTargeting", menuName = "Scriptable Objects/DirectionTargeting")]
public class DirectionTargetingDef : TargetingDefinition
{
    public override TargetingSystemBase CreateTargetingInstance()
    {
        DirectionTargetingSystem targetingSystem = new DirectionTargetingSystem();
        targetingSystem.MainMarkPrefab = TargetMarkPrefab;
        return targetingSystem;
    }

}
