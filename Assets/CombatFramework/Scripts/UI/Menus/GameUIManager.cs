using System.Collections.Generic;
using UnityEngine;

namespace DungeonCrawler.UI
{
    public class GameUIManager : MonoBehaviour
    {
        public static GameUIManager Instance { get; private set; }

        private readonly Dictionary<System.Type, UIBase> uiLookup = new();

        private MenuUI currentMenu;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            RegisterAllUI();


        }

        private void Start()
        {
            //Get<GameHUD>().Initialize(PlayerController.instance);
            //Get<InventoryUI>().Initialize(PlayerController.instance.inventory);
        }

        private void RegisterAllUI()
        {
            UIBase[] allUI = GetComponentsInChildren<UIBase>(true);

            foreach (UIBase ui in allUI)
            {
                uiLookup[ui.GetType()] = ui;
            }
        }

        public T Get<T>() where T : UIBase
        {
            if (uiLookup.TryGetValue(typeof(T), out UIBase ui))
                return ui as T;

            Debug.LogWarning($"UI not registered: {typeof(T).Name}");
            return null;
        }

        public void Show<T>() where T : UIBase
        {
            T ui = Get<T>();

            if (ui != null)
                ui.Show();
        }

        public void Hide<T>() where T : UIBase
        {
            T ui = Get<T>();

            if (ui != null)
                ui.Hide();
        }

        public void Toggle<T>() where T : UIBase
        {
            T ui = Get<T>();

            if (ui != null)
                ui.Toggle();
        }

        public void OpenMenu<T>() where T : MenuUI
        {
            T menu = Get<T>();

            if (menu == null)
                return;

            if (currentMenu != null && currentMenu != menu)
                currentMenu.Hide();

            currentMenu = menu;

            menu.Show();
        }

        public void CloseCurrentMenu()
        {
            if (currentMenu == null)
                return;

            currentMenu.Hide();
            currentMenu = null;
        }

        public bool IsMenuOpen => currentMenu != null && currentMenu.IsVisible;
    }
}