using UnityEngine;

public class HintTrigger : MonoBehaviour
{
    [Header("Hint Settings")]
    [TextArea(2, 5)]
    [SerializeField] private string hintText;

    [SerializeField] private string playerTag = "Player";

    private bool playerInside;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInside = true;

        GameEventsSystem.ShowHint(hintText);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        playerInside = false;

        GameEventsSystem.HideHint();
    }

    private void OnDisable()
    {
        if (playerInside)
        {
            playerInside = false;
            GameEventsSystem.HideHint();
        }
    }
}