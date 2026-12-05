#if UNITY_EDITOR
using Shop;
using UnityEditor;
using UnityEngine;

public sealed class PowerUpCatalogEditorWindow : EditorWindow
{
    private const string CatalogPath = "Assets/Resources/ShopCatalog.asset";
    private ShopCatalog catalog;
    private SerializedObject serializedCatalog;
    private SerializedProperty itemsProperty;
    private Vector2 scrollPosition;

    [MenuItem("Tools/Shop/Power Up Catalog")]
    public static void ShowWindow()
    {
        GetWindow<PowerUpCatalogEditorWindow>("Power Ups");
    }

    private void OnEnable() => LoadCatalog();

    private void OnGUI()
    {
        if (catalog == null)
        {
            EditorGUILayout.HelpBox("ShopCatalog.asset could not be found.", MessageType.Error);
            if (GUILayout.Button("Reload Catalog")) LoadCatalog();
            return;
        }

        serializedCatalog.Update();
        EditorGUILayout.LabelField("Power Up Catalog", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Add a PowerUpDefinition asset, set its shop data, and assign the sprite used by the shop UI.", MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Power Up", GUILayout.Height(26))) AddPowerUp();
        if (GUILayout.Button("Save", GUILayout.Height(26))) SaveCatalog();
        EditorGUILayout.EndHorizontal();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        int powerUpCount = 0;
        for (int i = 0; i < itemsProperty.arraySize; i++)
        {
            SerializedProperty item = itemsProperty.GetArrayElementAtIndex(i);
            if (item.FindPropertyRelative("category").enumValueIndex != (int)ShopItemCategory.PowerUp)
                continue;

            powerUpCount++;
            DrawPowerUp(item, i, powerUpCount);
        }

        if (powerUpCount == 0)
            EditorGUILayout.HelpBox("No powerups are registered in the catalog.", MessageType.Warning);
        EditorGUILayout.EndScrollView();

        if (serializedCatalog.ApplyModifiedProperties())
            EditorUtility.SetDirty(catalog);
    }

    private void DrawPowerUp(SerializedProperty item, int itemIndex, int displayIndex)
    {
        SerializedProperty powerUp = item.FindPropertyRelative("powerUp");
        SerializedProperty icon = item.FindPropertyRelative("icon");

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Power Up {displayIndex}", EditorStyles.boldLabel);
        bool remove = GUILayout.Button("Remove", GUILayout.Width(70));
        EditorGUILayout.EndHorizontal();

        if (remove)
        {
            itemsProperty.DeleteArrayElementAtIndex(itemIndex);
            EditorGUILayout.EndVertical();
            return;
        }

        EditorGUILayout.PropertyField(powerUp, new GUIContent("Behavior Asset"));
        EditorGUILayout.PropertyField(icon, new GUIContent("UI Icon"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("id"), new GUIContent("ID"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("displayName"), new GUIContent("Display Name"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("price"), new GUIContent("Price"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("description"), new GUIContent("Description"));

        if (powerUp.objectReferenceValue == null)
            EditorGUILayout.HelpBox("Assign a PowerUpDefinition behavior asset.", MessageType.Warning);
        if (icon.objectReferenceValue == null)
            EditorGUILayout.HelpBox("Assign a Sprite for the shop UI.", MessageType.Warning);

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(4);
    }

    private void AddPowerUp()
    {
        serializedCatalog.Update();
        int newIndex = itemsProperty.arraySize;
        itemsProperty.InsertArrayElementAtIndex(newIndex);
        SerializedProperty item = itemsProperty.GetArrayElementAtIndex(newIndex);
        item.FindPropertyRelative("id").stringValue = $"powerup.new_{newIndex + 1}";
        item.FindPropertyRelative("displayName").stringValue = "New Power Up";
        item.FindPropertyRelative("category").enumValueIndex = (int)ShopItemCategory.PowerUp;
        item.FindPropertyRelative("price").intValue = 100;
        item.FindPropertyRelative("description").stringValue = string.Empty;
        item.FindPropertyRelative("icon").objectReferenceValue = null;
        item.FindPropertyRelative("powerUp").objectReferenceValue = null;
        serializedCatalog.ApplyModifiedProperties();
        EditorUtility.SetDirty(catalog);
    }

    private void SaveCatalog()
    {
        serializedCatalog.ApplyModifiedProperties();
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private void LoadCatalog()
    {
        catalog = AssetDatabase.LoadAssetAtPath<ShopCatalog>(CatalogPath);
        if (catalog == null)
        {
            string[] guids = AssetDatabase.FindAssets("t:ShopCatalog");
            if (guids.Length > 0)
                catalog = AssetDatabase.LoadAssetAtPath<ShopCatalog>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        if (catalog != null)
        {
            serializedCatalog = new SerializedObject(catalog);
            itemsProperty = serializedCatalog.FindProperty("items");
        }
    }
}
#endif
