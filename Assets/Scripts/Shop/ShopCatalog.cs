using System.Collections.Generic;
using UnityEngine;

namespace Shop
{
    [CreateAssetMenu(menuName = "Shop/Shop Catalog", fileName = "ShopCatalog")]
    public class ShopCatalog : ScriptableObject
    {
        [SerializeField] private List<ShopItemDefinition> items = new List<ShopItemDefinition>();

        public IReadOnlyList<ShopItemDefinition> Items => items;

        public ShopItemDefinition Find(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                return null;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null && items[i].id == itemId)
                    return items[i];
            }

            return null;
        }

        public bool AddOrUpdate(ShopItemDefinition item)
        {
            if (item == null || string.IsNullOrEmpty(item.id))
                return false;

            ShopItemDefinition existing = Find(item.id);
            if (existing != null)
            {
                existing.displayName = item.displayName;
                existing.category = item.category;
                existing.price = item.price;
                existing.description = item.description;
                existing.icon = item.icon;
                existing.primaryColor = item.primaryColor;
                existing.secondaryColor = item.secondaryColor;
                existing.worldColor = item.worldColor;
                existing.powerUp = item.powerUp;
                return false;
            }

            items.Add(item);
            return true;
        }
    }
}
