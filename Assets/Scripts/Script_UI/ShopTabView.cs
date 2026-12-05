using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class ShopTabView : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private TextMeshProUGUI label;

        private Sprite _activeSprite;
        private Sprite _inactiveSprite;

        public void Bind(string text, Sprite activeSprite, Sprite inactiveSprite, Action onClick)
        {
            _activeSprite = activeSprite;
            _inactiveSprite = inactiveSprite;
            if (label != null) label.text = text;

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => onClick?.Invoke());
            }
        }

        public void SetActive(bool active)
        {
            if (background != null)
                background.sprite = active ? _activeSprite : _inactiveSprite;
        }
    }
}
