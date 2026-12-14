using UnityEngine;
using UnityEngine.InputSystem;

public class QuitGame : MonoBehaviour
{
    [SerializeField] private Key quitKey = Key.Escape;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current[quitKey].wasPressedThisFrame)
        {
            Quit();
        }
    }

    private void Quit()
    {
        Debug.Log("Quitting Game...");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}