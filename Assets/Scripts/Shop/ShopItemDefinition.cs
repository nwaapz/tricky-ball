using System;
using UnityEngine;

namespace Shop
{
    public enum ShopItemCategory
    {
        PowerUp,
        BallSkin,
        Theme
    }

    [Serializable]
    public class ShopItemDefinition
    {
        public string id;
        public string displayName;
        public ShopItemCategory category;
        [Min(0)] public int price;
        [TextArea] public string description;
        public Sprite icon;

        [Header("Appearance")]
        public Color primaryColor = Color.white;
        public Color secondaryColor = Color.white;
        public Color worldColor = Color.white;

        [Header("Power-up")]
        public PowerUpDefinition powerUp;

        public bool IsAppearance => category == ShopItemCategory.BallSkin || category == ShopItemCategory.Theme;
        public bool IsPowerUp => category == ShopItemCategory.PowerUp && powerUp != null;
    }
}
