using UltimateArcadeShooter;
using UnityEngine;

public class StatusScreenViewer : MonoBehaviour
{
    public StatusController StatusController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;


        Vector3 worldPoint = transform.position + new Vector3(0, 4, 0);
        Vector3 screenPosition = CameraControl.m_Current.m_Camera.WorldToScreenPoint(worldPoint);
        screenPosition.y = Screen.height - screenPosition.y;
        screenPosition.y -= 40;

        for (int i = 0; i < StatusController.activeEffects.Count; i++)
        {
            StatusEffectDef def = StatusController.activeEffects[i].Def;
            StatusEffect eff = StatusController.activeEffects[i];
            //Color color = def.effectTextColor;
            //color.a = eff.TimeRemaining;
            //style.normal.textColor = color;
            

            string durationText = ((int)(eff.TimeRemaining + .1f)).ToString();

            string effString = $"{def.StatusEffectTitle}  {durationText}s";
            GUI.Label(new Rect(screenPosition + new Vector3(-50, -20, 0), new Vector2(100, 40)), effString, style);
            screenPosition.y -= 20;
        }
    }
}
