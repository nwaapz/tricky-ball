using System;
using System.Collections.Generic;
using DataStructure.SaveData;
using ScriptableObjects.Services;
using UnityEngine;

namespace Shop
{
    public static class ShopService
    {
        private const string CatalogResourceName = "ShopCatalog";
        private static ShopCatalog _catalog;
        private static List<ShopItemDefinition> _fallbackItems;
        private static List<ShopItemDefinition> _jsonItems;
        private static List<ShopItemCategory> _jsonCategoryOrder;
        private static List<ShopItemDefinition> _combinedItems;

        public static event Action StateChanged;

        public static IReadOnlyList<ShopItemDefinition> Items => GetItems();

        public static IReadOnlyList<ShopItemCategory> CategoryOrder
        {
            get
            {
                if (_jsonCategoryOrder != null && _jsonCategoryOrder.Count > 0)
                    return _jsonCategoryOrder;

                return new[] { ShopItemCategory.PowerUp, ShopItemCategory.BallSkin, ShopItemCategory.Theme };
            }
        }

        public static int GetPrice(string itemId)
        {
            return ShopPriceOverrideService.GetPrice(Find(itemId));
        }

        public static void NotifyStateChanged()
        {
            StateChanged?.Invoke();
        }

        public static void ApplyJsonConfiguration(ShopPriceOverrideFile file)
        {
            _jsonItems = new List<ShopItemDefinition>();
            _jsonCategoryOrder = ParseCategoryOrder(file.sectionOrder);

            if (file.items == null)
                file.items = new List<ShopJsonItem>();

            for (int i = 0; i < file.items.Count; i++)
            {
                ShopItemDefinition item = CreateJsonItem(file.items[i]);
                if (item != null)
                    _jsonItems.Add(item);
            }

            _combinedItems = null;
        }

        public static ShopItemDefinition Find(string itemId)
        {
            IReadOnlyList<ShopItemDefinition> items = GetItems();
            for (int i = 0; i < items.Count; i++)
                if (items[i] != null && items[i].id == itemId)
                    return items[i];

            return null;
        }

        public static bool IsUnlocked(string itemId)
        {
            return Find(itemId) != null && PlayerPrefsSaveService.Main.Data.HasUnlockedShopItem(itemId);
        }

        public static bool IsEquipped(string itemId)
        {
            ShopItemDefinition item = Find(itemId);
            PlayerSaveData data = PlayerPrefsSaveService.Main.Data;

            if (item == null || !data.HasUnlockedShopItem(itemId))
                return false;

            return item.category == ShopItemCategory.BallSkin
                ? data.equippedBallSkinId == item.id
                : data.equippedThemeId == item.id;
        }

        public static bool TryBuy(string itemId)
        {
            ShopItemDefinition item = Find(itemId);
            PlayerSaveData data = PlayerPrefsSaveService.Main.Data;

            bool isPowerUp = item != null && item.IsPowerUp;
            if (item == null || (!isPowerUp && data.HasUnlockedShopItem(itemId)) || !data.TrySpendCoins(ShopPriceOverrideService.GetPrice(item)))
                return false;

            data.UnlockShopItem(itemId);
            if (isPowerUp)
                data.AddPowerUpCharge(itemId);

            PlayerPrefsSaveService.Main.Save();
            StateChanged?.Invoke();
            return true;
        }

        public static bool TryEquip(string itemId)
        {
            ShopItemDefinition item = Find(itemId);
            PlayerSaveData data = PlayerPrefsSaveService.Main.Data;

            if (item == null || !data.HasUnlockedShopItem(itemId))
                return false;

            if (item.category == ShopItemCategory.BallSkin)
                data.equippedBallSkinId = item.id;
            else if (item.category == ShopItemCategory.Theme)
                data.equippedThemeId = item.id;
            else
                return false;

            PlayerPrefsSaveService.Main.Save();
            StateChanged?.Invoke();
            return true;
        }

        public static bool TryActivatePowerUp(string itemId, PowerUpRuntimeContext context)
        {
            IPowerUpStrategy strategy = CreatePowerUpStrategy(itemId);
            if (strategy == null || context == null)
                return false;

            PlayerSaveData data = PlayerPrefsSaveService.Main.Data;
            if (!data.TryConsumePowerUpCharge(itemId))
                return false;

            strategy.Apply(context);
            PlayerPrefsSaveService.Main.Save();
            StateChanged?.Invoke();
            return true;
        }

        public static bool TryApplyPowerUpForTesting(string itemId, PowerUpRuntimeContext context)
        {
            IPowerUpStrategy strategy = CreatePowerUpStrategy(itemId);
            if (strategy == null || context == null)
                return false;

            strategy.Apply(context);
            return true;
        }

        public static int GetPowerUpCharges(string itemId)
        {
            return PlayerPrefsSaveService.Main.Data.GetPowerUpCharges(itemId);
        }

        public static float GetPowerUpDuration(string itemId)
        {
            ShopItemDefinition item = Find(itemId);
            return item == null || item.powerUp == null ? 0f : item.powerUp.GetDurationSeconds();
        }

        public static ShopItemDefinition EquippedBallSkin => Find(PlayerPrefsSaveService.Main.Data.equippedBallSkinId);
        public static ShopItemDefinition EquippedTheme => Find(PlayerPrefsSaveService.Main.Data.equippedThemeId);

        private static IPowerUpStrategy CreatePowerUpStrategy(string itemId)
        {
            ShopItemDefinition item = Find(itemId);
            return item == null || !item.IsPowerUp ? null : PowerUpFactory.Create(item.powerUp);
        }

        private static IReadOnlyList<ShopItemDefinition> GetItems()
        {
            if (_combinedItems != null)
                return _combinedItems;

            ShopCatalog catalog = GetCatalog();
            IReadOnlyList<ShopItemDefinition> baseItems = catalog != null && catalog.Items.Count > 0
                ? catalog.Items
                : GetFallbackItems();

            _combinedItems = new List<ShopItemDefinition>(baseItems);
            if (_jsonItems != null)
            {
                for (int i = 0; i < _jsonItems.Count; i++)
                {
                    ShopItemDefinition jsonItem = _jsonItems[i];
                    if (FindInList(_combinedItems, jsonItem.id) == null)
                        _combinedItems.Add(jsonItem);
                }
            }

            return _combinedItems;
        }

        private static ShopItemDefinition FindInList(List<ShopItemDefinition> items, string itemId)
        {
            for (int i = 0; i < items.Count; i++)
                if (items[i] != null && items[i].id == itemId)
                    return items[i];
            return null;
        }

        private static List<ShopItemCategory> ParseCategoryOrder(List<string> sectionOrder)
        {
            List<ShopItemCategory> result = new List<ShopItemCategory>();
            if (sectionOrder == null)
                return result;

            for (int i = 0; i < sectionOrder.Count; i++)
                if (Enum.TryParse(sectionOrder[i], true, out ShopItemCategory category) && !result.Contains(category))
                    result.Add(category);

            ShopItemCategory[] defaults = { ShopItemCategory.PowerUp, ShopItemCategory.BallSkin, ShopItemCategory.Theme };
            for (int i = 0; i < defaults.Length; i++)
                if (!result.Contains(defaults[i]))
                    result.Add(defaults[i]);

            return result;
        }

        public static ShopItemDefinition CreateJsonItem(ShopJsonItem source)
        {
            if (source == null || string.IsNullOrWhiteSpace(source.id) || source.price < 0)
                return null;

            if (!Enum.TryParse(source.category, true, out ShopItemCategory category))
                return null;

            PowerUpDefinition powerUp = string.IsNullOrWhiteSpace(source.powerUpResource)
                ? null
                : Resources.Load<PowerUpDefinition>(source.powerUpResource);

            if (category == ShopItemCategory.PowerUp && powerUp == null)
                return null;

            return new ShopItemDefinition
            {
                id = source.id,
                displayName = string.IsNullOrWhiteSpace(source.displayName) ? source.id : source.displayName,
                category = category,
                price = source.price,
                description = source.description,
                icon = string.IsNullOrWhiteSpace(source.iconResource) ? null : Resources.Load<Sprite>(source.iconResource),
                powerUp = powerUp,
                primaryColor = source.primaryColor == null ? Color.white : source.primaryColor.ToColor(),
                secondaryColor = source.secondaryColor == null ? Color.white : source.secondaryColor.ToColor(),
                worldColor = source.worldColor == null ? Color.white : source.worldColor.ToColor()
            };
        }

        private static ShopCatalog GetCatalog()
        {
            if (!_catalog)
                _catalog = Resources.Load<ShopCatalog>(CatalogResourceName);
            return _catalog;
        }

        private static List<ShopItemDefinition> GetFallbackItems()
        {
            if (_fallbackItems != null)
                return _fallbackItems;

            _fallbackItems = new List<ShopItemDefinition>
            {
                new ShopItemDefinition { id = "powerup.score_boost", displayName = "Score Boost", category = ShopItemCategory.PowerUp, price = 50, description = "Double score gains for one run.", powerUp = Resources.Load<PowerUpDefinition>("ScoreBoostPowerUp") },
                new ShopItemDefinition { id = "powerup.shield", displayName = "Shield", category = ShopItemCategory.PowerUp, price = 75, description = "Block one collision in the next run.", powerUp = Resources.Load<PowerUpDefinition>("ShieldPowerUp") },
                new ShopItemDefinition { id = "powerup.clear_threats", displayName = "Clear Threats", category = ShopItemCategory.PowerUp, price = 100, description = "Remove all currently spawned threats.", powerUp = Resources.Load<PowerUpDefinition>("ClearThreatsPowerUp") },
                new ShopItemDefinition { id = "ball.sunset", displayName = "Sunset Ball", category = ShopItemCategory.BallSkin, price = 100, primaryColor = new Color(1f, 0.32f, 0.25f), secondaryColor = new Color(1f, 0.78f, 0.22f) },
                new ShopItemDefinition { id = "ball.ocean", displayName = "Ocean Ball", category = ShopItemCategory.BallSkin, price = 125, primaryColor = new Color(0.15f, 0.75f, 1f), secondaryColor = new Color(0.2f, 0.35f, 1f) },
                new ShopItemDefinition { id = "theme.twilight", displayName = "Twilight World", category = ShopItemCategory.Theme, price = 150, primaryColor = new Color(0.45f, 0.5f, 1f), worldColor = new Color(0.06f, 0.08f, 0.2f) },
                new ShopItemDefinition { id = "theme.mint", displayName = "Mint World", category = ShopItemCategory.Theme, price = 175, primaryColor = new Color(0.25f, 1f, 0.8f), worldColor = new Color(0.03f, 0.16f, 0.15f) }
            };
            return _fallbackItems;
        }

    }
}
