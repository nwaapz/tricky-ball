using System;
using UnityEngine;

namespace UI
{
    public sealed class PopupServiceLocator : MonoBehaviour
    {
        public static PopupServiceLocator Instance { get; private set; }

        [SerializeField] private ShopMessagePopup popupPrefab;
        [SerializeField] private Transform popupParent;
        private ShopMessagePopup _activePopup;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool ShowMessage(string message, Action onPurchaseCoin = null)
        {
            if (popupPrefab == null)
            {
                Debug.LogWarning("PopupServiceLocator has no popup prefab assigned.", this);
                return false;
            }

            if (_activePopup != null)
                Destroy(_activePopup.gameObject);

            Transform parent = popupParent != null ? popupParent : transform;
            _activePopup = Instantiate(popupPrefab, parent);
            _activePopup.Show(message, onPurchaseCoin);
            return true;
        }

        public void CloseActivePopup()
        {
            if (_activePopup == null)
                return;

            Destroy(_activePopup.gameObject);
            _activePopup = null;
        }
    }
}
