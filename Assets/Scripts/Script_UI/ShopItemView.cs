using System;
using Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class ShopItemView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Sprite fallbackIcon;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI price;
        [Tooltip("Optional text used to show the saved powerup count.")]
        [SerializeField] private TextMeshProUGUI powerUpCountText;
        [SerializeField] private Image coinImage;
        [SerializeField] private TextMeshProUGUI actionLabel;
        [SerializeField] private Button actionButton;

        public void Bind(ShopItemDefinition item, Action<ShopItemDefinition> onAction)
        {
            if (icon != null) icon.sprite = item.icon != null ? item.icon : fallbackIcon;
            if (title != null) title.text = item.displayName;
            int currentPrice = ShopService.GetPrice(item.id);
            int powerUpCount = item.IsPowerUp ? ShopService.GetPowerUpCharges(item.id) : 0;
            if (powerUpCountText != null)
            {
                powerUpCountText.gameObject.SetActive(item.IsPowerUp);
                powerUpCountText.text = $"Count: {powerUpCount}";
            }
            if (price != null)
                price.text = item.IsPowerUp && powerUpCountText == null
                    ? $"{currentPrice} coins\nCharges: {ShopService.GetPowerUpCharges(item.id)}"
                    : $"{currentPrice} coins";
            if (coinImage != null)
                coinImage.gameObject.SetActive(item.IsPowerUp || !ShopService.IsUnlocked(item.id));
            if (actionLabel != null) actionLabel.text = GetActionLabel(item);

            if (actionButton != null)
            {
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(() => onAction?.Invoke(item));
            }
        }

        private static string GetActionLabel(ShopItemDefinition item)
        {
            if (item.IsPowerUp)
                return ShopService.GetPrice(item.id).ToString();

            if (!ShopService.IsUnlocked(item.id))
                return ShopService.GetPrice(item.id).ToString();

            return ShopService.IsEquipped(item.id) ? "EQUIPPED" : "EQUIP";
        }
    }
}
