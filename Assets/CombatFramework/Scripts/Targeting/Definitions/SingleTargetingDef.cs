using UnityEngine;

[CreateAssetMenu(fileName = "SingleTargetingDef", menuName = "Scriptable Objects/SingleTargetingDef")]
public class SingleTargetingDef : TargetingDefinition
{
    public override TargetingSystemBase CreateTargetingInstance()
    {
        SingleTargetingSystem targetingSystem = new SingleTargetingSystem();
        targetingSystem.MainMarkPrefab = TargetMarkPrefab;
        return targetingSystem;
    }

}
