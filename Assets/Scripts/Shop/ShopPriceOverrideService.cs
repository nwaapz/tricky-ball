using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shop
{
    [Serializable]
    public sealed class ShopPriceOverrideEntry
    {
        public string id;
        public int price;
    }

    [Serializable]
    public sealed class ShopJsonColor
    {
        public float r = 1f;
        public float g = 1f;
        public float b = 1f;
        public float a = 1f;

        public Color ToColor()
        {
            return new Color(r, g, b, a);
        }
    }

    [Serializable]
    public sealed class ShopJsonItem
    {
        public string id;
        public string displayName;
        public string category;
        public int price;
        public string description;
        public string iconResource;
        public string powerUpResource;
        public ShopJsonColor primaryColor = new ShopJsonColor();
        public ShopJsonColor secondaryColor = new ShopJsonColor();
        public ShopJsonColor worldColor = new ShopJsonColor();
    }

    [Serializable]
    public sealed class ShopPriceOverrideFile
    {
        public List<ShopPriceOverrideEntry> prices = new List<ShopPriceOverrideEntry>();
        public List<string> sectionOrder = new List<string>();
        public List<ShopJsonItem> items = new List<ShopJsonItem>();
    }

    public static class ShopPriceOverrideService
    {
        private static readonly Dictionary<string, int> Overrides = new Dictionary<string, int>();

        public static bool TryParse(string json, out ShopPriceOverrideFile file, out string error)
        {
            file = null;
            error = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                error = "The JSON is empty.";
                return false;
            }

            try
            {
                file = JsonUtility.FromJson<ShopPriceOverrideFile>(json);
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }

            if (file == null || file.prices == null)
            {
                if (file == null)
                {
                    error = "JSON could not be parsed.";
                    return false;
                }

                file.prices = new List<ShopPriceOverrideEntry>();
            }

            if (file.sectionOrder == null)
                file.sectionOrder = new List<string>();
            if (file.items == null)
                file.items = new List<ShopJsonItem>();

            if (file.prices.Count == 0 && file.sectionOrder.Count == 0 && file.items.Count == 0)
            {
                error = "JSON must contain prices, sectionOrder, or items.";
                return false;
            }

            return true;
        }

        public static bool ApplyJson(string json, out string error)
        {
            if (!TryParse(json, out ShopPriceOverrideFile file, out error))
                return false;

            Overrides.Clear();
            if (file.prices == null)
                file.prices = new List<ShopPriceOverrideEntry>();

            for (int i = 0; i < file.prices.Count; i++)
            {
                ShopPriceOverrideEntry entry = file.prices[i];
                if (entry == null || string.IsNullOrWhiteSpace(entry.id) || entry.price < 0)
                    continue;

                Overrides[entry.id] = entry.price;
            }

            ShopService.ApplyJsonConfiguration(file);
            ShopService.NotifyStateChanged();
            return true;
        }

        public static int GetPrice(ShopItemDefinition item)
        {
            if (item != null && !string.IsNullOrEmpty(item.id) && Overrides.TryGetValue(item.id, out int price))
                return price;

            return item == null ? 0 : item.price;
        }
    }
}
