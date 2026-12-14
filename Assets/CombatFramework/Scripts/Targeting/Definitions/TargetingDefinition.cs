using System;
using UnityEngine;

public abstract class TargetingDefinition : ScriptableObject
{
    public GameObject TargetMarkPrefab;
    public abstract TargetingSystemBase CreateTargetingInstance();

}
