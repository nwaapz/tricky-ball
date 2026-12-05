using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace Shop
{
    public sealed class ShopPriceRuntimeLoader : MonoBehaviour
    {
        [Header("Local fallback")]
        [SerializeField] private TextAsset localJson;
        [SerializeField] private bool loadResourcesFallback = true;
        [SerializeField] private string resourcesFileName = "ShopPrices";

        [Header("Online override")]
        [SerializeField] private string onlineJsonUrl;
        [SerializeField] private bool loadOnlineOnStart;

        private void Start()
        {
            LoadLocalPrices();
            if (loadOnlineOnStart && !string.IsNullOrWhiteSpace(onlineJsonUrl))
                StartCoroutine(LoadOnlinePrices());
        }

        public void LoadLocalPrices()
        {
            TextAsset source = localJson;
            if (source == null && loadResourcesFallback)
                source = Resources.Load<TextAsset>(resourcesFileName);

            if (source != null && !ShopPriceOverrideService.ApplyJson(source.text, out string error))
                Debug.LogWarning($"Shop price JSON could not be loaded: {error}", this);
        }

        public void RefreshOnlinePrices()
        {
            if (!string.IsNullOrWhiteSpace(onlineJsonUrl))
                StartCoroutine(LoadOnlinePrices());
        }

        private IEnumerator LoadOnlinePrices()
        {
            using (UnityWebRequest request = UnityWebRequest.Get(onlineJsonUrl))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"Shop price JSON request failed: {request.error}", this);
                    yield break;
                }

                if (!ShopPriceOverrideService.ApplyJson(request.downloadHandler.text, out string error))
                    Debug.LogWarning($"Online shop price JSON is invalid: {error}", this);
            }
        }
    }
}
