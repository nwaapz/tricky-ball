using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class ShopMessagePopup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI messageText;
        [SerializeField] private Button purchaseCoinButton;
        [SerializeField] private Button backButton;

        private void Awake()
        {
            EnsureDefaultControls();
        }

        public void Show(string message, Action onPurchaseCoin)
        {
            gameObject.SetActive(true);
            if (messageText != null)
                messageText.text = message;

            if (purchaseCoinButton != null)
            {
                purchaseCoinButton.onClick.RemoveAllListeners();
                purchaseCoinButton.onClick.AddListener(() =>
                {
                    onPurchaseCoin?.Invoke();
                    Close();
                });
            }

            if (backButton != null)
            {
                backButton.onClick.RemoveAllListeners();
                backButton.onClick.AddListener(Close);
            }
        }

        public void Close()
        {
            gameObject.SetActive(false);
        }

        private void EnsureDefaultControls()
        {
            if (messageText == null)
                messageText = CreateText("Message", new Vector2(0f, 50f), new Vector2(420f, 70f), 32f);
            if (purchaseCoinButton == null)
                purchaseCoinButton = CreateButton("Purchase Coin", new Vector2(-110f, -55f));
            if (backButton == null)
                backButton = CreateButton("Back", new Vector2(110f, -55f));
        }

        private TextMeshProUGUI CreateText(string objectName, Vector2 position, Vector2 size, float fontSize)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform));
            textObject.transform.SetParent(transform, false);
            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = fontSize;
            text.enableAutoSizing = true;
            text.fontSizeMin = 18f;
            text.fontSizeMax = fontSize;
            return text;
        }

        private Button CreateButton(string label, Vector2 position)
        {
            GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(190f, 56f);

            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.18f, 0.35f, 0.75f, 1f);
            Button button = buttonObject.GetComponent<Button>();

            TextMeshProUGUI text = CreateText(label + " Label", position, new Vector2(170f, 48f), 22f);
            text.transform.SetParent(buttonObject.transform, false);
            text.rectTransform.anchoredPosition = Vector2.zero;
            text.rectTransform.sizeDelta = new Vector2(-10f, -6f);
            text.text = label;
            button.targetGraphic = image;
            return button;
        }
    }
}
