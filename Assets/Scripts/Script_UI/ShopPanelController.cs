using System.Collections.Generic;
using ScriptableObjects.Services;
using Shop;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class ShopPanelController : MonoBehaviour
    {
        [Header("Spawned Views")]
        [SerializeField] private ShopTabView tabPrefab;
        [SerializeField] private ShopItemView itemPrefab;

        [Header("Containers")]
        [SerializeField] private Transform tabsContainer;
        [SerializeField] private Transform powerUpsContent;
        [SerializeField] private Transform playerThemesContent;
        [SerializeField] private Transform ringThemesContent;

        [Header("Currency")]
        [SerializeField] private TextMeshProUGUI playerCoinsText;

        [Header("Tab Appearance")]
        [SerializeField] private Sprite activeTabSprite;
        [SerializeField] private Sprite inactiveTabSprite;

        private readonly List<ShopTabView> _tabs = new List<ShopTabView>();
        private readonly List<Transform> _pages = new List<Transform>();
        private ShopItemCategory[] _categories;

        private bool _initialized;
        private int _activePage;

        private void Awake()
        {
            _pages.Add(powerUpsContent);
            _pages.Add(playerThemesContent);
            _pages.Add(ringThemesContent);
            Initialize();
        }

        private void OnEnable() => ShopService.StateChanged += Refresh;

        private void OnDisable() => ShopService.StateChanged -= Refresh;

        private void Initialize()
        {
            if (_initialized)
                return;

            if (tabPrefab == null || itemPrefab == null || tabsContainer == null || HasMissingPage())
            {
                Debug.LogWarning("ShopPanelController is missing an item prefab, tab prefab, tab container, or content page.", this);
                return;
            }

            _initialized = true;
            IReadOnlyList<ShopItemCategory> categoryOrder = ShopService.CategoryOrder;
            _categories = new ShopItemCategory[categoryOrder.Count];
            for (int i = 0; i < categoryOrder.Count; i++)
                _categories[i] = categoryOrder[i];

            ClearChildren(tabsContainer);
            for (int i = 0; i < _pages.Count; i++)
                ClearChildren(_pages[i]);

            for (int i = 0; i < _categories.Length; i++)
            {
                int pageIndex = i;
                ShopTabView tab = Instantiate(tabPrefab, tabsContainer);
                tab.Bind(GetCategoryLabel(_categories[i]), activeTabSprite, inactiveTabSprite, () => SelectPage(pageIndex));
                _tabs.Add(tab);
            }

            SelectPage(0);
        }

        private bool HasMissingPage()
        {
            for (int i = 0; i < _pages.Count; i++)
                if (_pages[i] == null)
                    return true;
            return false;
        }

        private static string GetCategoryLabel(ShopItemCategory category)
        {
            switch (category)
            {
                case ShopItemCategory.PowerUp: return "POWER UPS";
                case ShopItemCategory.BallSkin: return "PLAYER THEMES";
                case ShopItemCategory.Theme: return "RING THEMES";
                default: return category.ToString().ToUpperInvariant();
            }
        }

        private void SelectPage(int pageIndex)
        {
            if (!_initialized)
                return;

            _activePage = Mathf.Clamp(pageIndex, 0, _pages.Count - 1);
            for (int i = 0; i < _pages.Count; i++)
            {
                _pages[i].gameObject.SetActive(i == _activePage);
                _tabs[i].SetActive(i == _activePage);
            }

            Refresh();
        }

        private void Refresh()
        {
            if (!_initialized)
                return;

            IReadOnlyList<ShopItemDefinition> items = ShopService.Items;
            if (playerCoinsText != null)
                playerCoinsText.text = PlayerPrefsSaveService.Main.Data.coins.ToString();

            for (int pageIndex = 0; pageIndex < _pages.Count; pageIndex++)
            {
                Transform page = _pages[pageIndex];
                ClearChildren(page);

                for (int itemIndex = 0; itemIndex < items.Count; itemIndex++)
                {
                    ShopItemDefinition item = items[itemIndex];
                    if (item == null || item.category != _categories[pageIndex])
                        continue;

                    ShopItemView view = Instantiate(itemPrefab, page);
                    view.Bind(item, HandleItemAction);
                }
            }
        }

        private void HandleItemAction(ShopItemDefinition item)
        {
            bool isPurchase = item.IsPowerUp || !ShopService.IsUnlocked(item.id);
            if (isPurchase && PlayerPrefsSaveService.Main.Data.coins < ShopService.GetPrice(item.id))
            {
                if (PopupServiceLocator.Instance != null)
                    PopupServiceLocator.Instance.ShowMessage("Not enough coins");
                else
                    Debug.LogWarning("Cannot show insufficient-funds popup because PopupServiceLocator is not present.", this);
                return;
            }

            if (isPurchase)
                ShopService.TryBuy(item.id);
            else if (!ShopService.IsEquipped(item.id))
                ShopService.TryEquip(item.id);

            Refresh();
        }

        private static void ClearChildren(Transform parent)
        {
            if (parent == null)
                return;

            for (int i = parent.childCount - 1; i >= 0; i--)
                Destroy(parent.GetChild(i).gameObject);
        }
    }
}
