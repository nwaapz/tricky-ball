#if UNITY_EDITOR
using Shop;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

public sealed class ShopPriceEditorWindow : EditorWindow
{
    private const string CatalogPath = "Assets/Resources/ShopCatalog.asset";

    private TextAsset localJson;
    private string onlineJsonUrl;
    private ShopCatalog catalog;

    [MenuItem("Tools/Shop/Price Overrides")]
    public static void Open()
    {
        GetWindow<ShopPriceEditorWindow>("Shop Price Overrides");
    }

    private void OnEnable()
    {
        catalog = AssetDatabase.LoadAssetAtPath<ShopCatalog>(CatalogPath);
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Shop Price Overrides", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("JSON changes prices only. Item IDs must match the ShopCatalog IDs.", MessageType.Info);

        localJson = (TextAsset)EditorGUILayout.ObjectField("Local JSON", localJson, typeof(TextAsset), false);
        if (GUILayout.Button("Import Local JSON"))
            Import(localJson == null ? null : localJson.text);

        EditorGUILayout.Space(8);
        onlineJsonUrl = EditorGUILayout.TextField("Online JSON URL", onlineJsonUrl);
        if (GUILayout.Button("Import Online JSON"))
            ImportOnline();
    }

    private void Import(string json)
    {
        if (catalog == null)
        {
            EditorUtility.DisplayDialog("Shop Prices", "ShopCatalog.asset could not be found.", "OK");
            return;
        }

        if (!ShopPriceOverrideService.TryParse(json, out ShopPriceOverrideFile file, out string error))
        {
            EditorUtility.DisplayDialog("Shop Prices", error, "OK");
            return;
        }

        Undo.RecordObject(catalog, "Import Shop Prices");
        int applied = 0;
        int skipped = 0;
        for (int i = 0; i < file.prices.Count; i++)
        {
            ShopPriceOverrideEntry entry = file.prices[i];
            ShopItemDefinition item = catalog.Find(entry.id);
            if (item == null || entry.price < 0)
            {
                skipped++;
                continue;
            }

            item.price = entry.price;
            applied++;
        }

        for (int i = 0; i < file.items.Count; i++)
        {
            ShopItemDefinition item = ShopService.CreateJsonItem(file.items[i]);
            if (item == null)
            {
                skipped++;
                continue;
            }

            if (catalog.AddOrUpdate(item))
                applied++;
        }

        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Shop Prices", $"Applied: {applied}\nSkipped: {skipped}", "OK");
    }

    private void ImportOnline()
    {
        if (string.IsNullOrWhiteSpace(onlineJsonUrl))
        {
            EditorUtility.DisplayDialog("Shop Prices", "Enter an online JSON URL first.", "OK");
            return;
        }

        using (UnityWebRequest request = UnityWebRequest.Get(onlineJsonUrl))
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();
            while (!operation.isDone)
            {
                EditorUtility.DisplayProgressBar("Shop Prices", "Downloading price JSON...", operation.progress);
                System.Threading.Thread.Sleep(10);
            }

            EditorUtility.ClearProgressBar();
            if (request.result != UnityWebRequest.Result.Success)
            {
                EditorUtility.DisplayDialog("Shop Prices", request.error, "OK");
                return;
            }

            Import(request.downloadHandler.text);
        }
    }
}
#endif
