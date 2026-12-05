using System.Collections;
using Shop;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class PowerUpInGameItem : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Image fillImage;
        [SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private Button button;

        private string _itemId;
        private Coroutine _timedEffectRoutine;

        public void Bind(ShopItemDefinition item)
        {
            if (item == null || !item.IsPowerUp)
            {
                gameObject.SetActive(false);
                return;
            }

            _itemId = item.id;
            if (fillImage != null)
                fillImage.fillAmount = 0f;

            if (icon != null && item.icon != null)
                icon.sprite = item.icon;

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(Activate);
                button.interactable = true;
            }

            RefreshCount();
        }

        private void Activate()
        {
            if (string.IsNullOrEmpty(_itemId) || !PowerUpRuntimeService.TryActivate(_itemId))
                return;

            RefreshCount();

            float duration = ShopService.GetPowerUpDuration(_itemId);
            if (duration > 0f && button != null)
            {
                if (_timedEffectRoutine != null)
                    StopCoroutine(_timedEffectRoutine);
                _timedEffectRoutine = StartCoroutine(WaitForTimedEffect(duration));
            }
        }

        private IEnumerator WaitForTimedEffect(float duration)
        {
            button.interactable = false;

            if (fillImage != null)
                fillImage.fillAmount = 1f;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;

                if (fillImage != null)
                    fillImage.fillAmount = 1f - Mathf.Clamp01(elapsed / duration);

                yield return null;
            }

            if (fillImage != null)
                fillImage.fillAmount = 0f;

            _timedEffectRoutine = null;

            if (gameObject.activeInHierarchy && button != null)
            {
                RefreshCount();
                if (gameObject.activeInHierarchy)
                    button.interactable = true;
            }
        }

        private void RefreshCount()
        {
            int count = ShopService.GetPowerUpCharges(_itemId);
            if (countText != null)
                countText.text = count.ToString();

            if (count <= 0)
                gameObject.SetActive(false);
        }
    }
}
