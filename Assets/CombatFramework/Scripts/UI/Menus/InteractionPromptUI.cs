

using TMPro;
using UnityEngine;

namespace DungeonCrawler.UI
{
    public class InteractionPromptUI : HUDUI
    {
        [SerializeField] private TMP_Text interactText;
        public void ShowInteraction(string text)
        {
            Show();
            interactText.text = text;
        }

        public void HideInteraction()
        {
            Hide();
        }
    }
}