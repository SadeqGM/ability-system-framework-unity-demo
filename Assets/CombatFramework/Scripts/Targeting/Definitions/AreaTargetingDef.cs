using UnityEngine;

[CreateAssetMenu(fileName = "AreaTargetingDef", menuName = "Scriptable Objects/AreaTargetingDef")]
public class AreaTargetingDef : TargetingDefinition
{
    public override TargetingSystemBase CreateTargetingInstance()
    {
        AreaTargetingSystem targetingSystem = new AreaTargetingSystem();
        targetingSystem.MainMarkPrefab = TargetMarkPrefab;
        return targetingSystem;
    }

}
