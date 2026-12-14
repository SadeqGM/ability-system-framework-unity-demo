using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCharacterDebugUI : MonoBehaviour
{
    PlayerCharacter playerCharacter;
    [SerializeField] private InputActionReference showDebugAction;
    private bool show;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (playerCharacter == null)
        {
            playerCharacter = PlayerCharacter.Instance;
        }

#if UNITY_EDITOR
        if (showDebugAction.action.IsPressed())
            show = !show;
#endif
    }

    private void OnGUI()
    {
        if (!show) return;

        if (playerCharacter == null) return;

        GUI.Box(new Rect(10, 10, 420, 300), "Player Debug");

        GUILayout.BeginArea(new Rect(20, 40, 400, 260));
        GUILayout.Label($"Player State: {playerCharacter.Context.StateMachine.CurrentState}");
        GUILayout.EndArea();
    }
}
