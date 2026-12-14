using DungeonCrawler.UI;
using TMPro;
using UnityEngine;

public class HintUI : HUDUI
{
    [Header("UI References")]
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private CanvasGroup canvasGroup;


    private void Start()
    {
        HideHint();
    }

    private void OnEnable()
    {
        GameEventsSystem.OnShowHint += ShowHint;
        GameEventsSystem.OnHideHint += HideHint;
    }

    private void OnDisable()
    {
        GameEventsSystem.OnShowHint -= ShowHint;
        GameEventsSystem.OnHideHint -= HideHint;
    }

    private void ShowHint(string message)
    {
        hintText.text = message;
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void HideHint()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}