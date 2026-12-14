using UnityEngine;
using UnityEngine.Events;

namespace DungeonCrawler.UI
{
    /// <summary>
    /// Base class for every gameplay UI.
    /// </summary>
    public abstract class UIBase : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool hideOnStart = true;

        [Header("Events")]
        public UnityEvent OnOpened;
        public UnityEvent OnClosed;

        public bool IsVisible { get; private set; }

        protected virtual void Awake()
        {
            if (hideOnStart)
                gameObject.SetActive(false);

            IsVisible = gameObject.activeSelf;
        }

        public virtual void Show()
        {
            if (IsVisible)
                return;

            gameObject.SetActive(true);

            IsVisible = true;

            OnShow();

            OnOpened?.Invoke();
        }

        public virtual void Hide()
        {
            if (!IsVisible)
                return;

            OnHide();

            IsVisible = false;

            gameObject.SetActive(false);

            OnClosed?.Invoke();
        }

        public virtual void Toggle()
        {
            if (IsVisible)
                Hide();
            else
                Show();
        }

        protected virtual void OnShow()
        {
        }

        protected virtual void OnHide()
        {
        }
    }
}