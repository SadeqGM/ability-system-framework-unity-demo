#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Playables;
using UnityEngine;

[CustomEditor(typeof(BaseAbility))]
public class AbilityEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        //if (GUILayout.Button("Add PlayFX Action"))
        //{
            
        //    ability.actions.Add(new FXAction());
        //    EditorUtility.SetDirty(ability);
        //}

        var ability = (BaseAbility)target;
        //foreach (var item in ability.actions)
        //{
        //    item.DrawGUI();
        //}

        //if (GUILayout.Button("Add Damage Action"))
        //{
        //    var ability = (BaseAbility)target;
        //    ability.actions.Add(new DealDamageAction());
        //    EditorUtility.SetDirty(ability);
        //}
    }
}
#endif
