#if UNITY_EDITOR
using Shop;
using UnityEditor;
using UnityEngine;

public abstract class ThemeCatalogEditorWindowBase : EditorWindow
{
    private const string CatalogPath = "Assets/Resources/ShopCatalog.asset";

    protected abstract ShopItemCategory Category { get; }
    protected abstract string ThemeLabel { get; }
    protected abstract string NewIdPrefix { get; }

    private ShopCatalog catalog;
    private SerializedObject serializedCatalog;
    private SerializedProperty itemsProperty;
    private Vector2 scrollPosition;

    protected virtual void OnEnable() => LoadCatalog();

    protected virtual void OnGUI()
    {
        if (catalog == null)
        {
            EditorGUILayout.HelpBox("ShopCatalog.asset could not be found.", MessageType.Error);
            if (GUILayout.Button("Reload Catalog")) LoadCatalog();
            return;
        }

        serializedCatalog.Update();
        EditorGUILayout.LabelField($"{ThemeLabel} Setup", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Manage catalog entries, shop metadata, UI icons, and all appearance colors for this theme type.", MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button($"Add {ThemeLabel}", GUILayout.Height(26))) AddTheme();
        if (GUILayout.Button("Save", GUILayout.Height(26))) SaveCatalog();
        if (GUILayout.Button("Select Catalog", GUILayout.Height(26))) Selection.activeObject = catalog;
        EditorGUILayout.EndHorizontal();

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        int themeCount = 0;
        for (int i = 0; i < itemsProperty.arraySize; i++)
        {
            SerializedProperty item = itemsProperty.GetArrayElementAtIndex(i);
            if (item.FindPropertyRelative("category").enumValueIndex != (int)Category)
                continue;

            themeCount++;
            DrawTheme(item, i, themeCount);
        }

        if (themeCount == 0)
            EditorGUILayout.HelpBox($"No {ThemeLabel.ToLowerInvariant()} are registered in the catalog.", MessageType.Warning);
        EditorGUILayout.EndScrollView();

        if (serializedCatalog.ApplyModifiedProperties())
            EditorUtility.SetDirty(catalog);
    }

    private void DrawTheme(SerializedProperty item, int itemIndex, int displayIndex)
    {
        SerializedProperty id = item.FindPropertyRelative("id");
        SerializedProperty icon = item.FindPropertyRelative("icon");

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"{ThemeLabel} {displayIndex}", EditorStyles.boldLabel);
        bool remove = GUILayout.Button("Remove", GUILayout.Width(70));
        EditorGUILayout.EndHorizontal();

        if (remove)
        {
            Undo.RecordObject(catalog, $"Remove {ThemeLabel}");
            itemsProperty.DeleteArrayElementAtIndex(itemIndex);
            EditorGUILayout.EndVertical();
            return;
        }

        EditorGUILayout.PropertyField(id, new GUIContent("ID"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("displayName"), new GUIContent("Display Name"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("price"), new GUIContent("Price"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("description"), new GUIContent("Description"));
        EditorGUILayout.PropertyField(icon, new GUIContent("UI Icon"));

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Appearance", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(item.FindPropertyRelative("primaryColor"), new GUIContent(Category == ShopItemCategory.BallSkin ? "Ball Primary Color" : "Ring Color"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("secondaryColor"), new GUIContent("Ball Secondary Color"));
        EditorGUILayout.PropertyField(item.FindPropertyRelative("worldColor"), new GUIContent("World Color"));

        Sprite sprite = icon.objectReferenceValue as Sprite;
        if (sprite == null)
            EditorGUILayout.HelpBox("Assign a Sprite for the shop UI.", MessageType.Warning);
        else
        {
            Texture2D preview = AssetPreview.GetAssetPreview(sprite);
            if (preview != null)
                GUILayout.Label(preview, GUILayout.Width(64), GUILayout.Height(64));
        }

        if (string.IsNullOrWhiteSpace(id.stringValue))
            EditorGUILayout.HelpBox("ID is required and should remain stable after release.", MessageType.Warning);
        if (HasDuplicateId(id.stringValue, itemIndex))
            EditorGUILayout.HelpBox("Duplicate ID detected in this theme category.", MessageType.Error);

        EditorGUILayout.EndVertical();
        EditorGUILayout.Space(4);
    }

    private void AddTheme()
    {
        serializedCatalog.Update();
        Undo.RecordObject(catalog, $"Add {ThemeLabel}");
        int newIndex = itemsProperty.arraySize;
        itemsProperty.InsertArrayElementAtIndex(newIndex);
        SerializedProperty item = itemsProperty.GetArrayElementAtIndex(newIndex);
        item.FindPropertyRelative("id").stringValue = $"{NewIdPrefix}.new_{newIndex + 1}";
        item.FindPropertyRelative("displayName").stringValue = $"New {ThemeLabel}";
        item.FindPropertyRelative("category").enumValueIndex = (int)Category;
        item.FindPropertyRelative("price").intValue = 100;
        item.FindPropertyRelative("description").stringValue = string.Empty;
        item.FindPropertyRelative("icon").objectReferenceValue = null;
        item.FindPropertyRelative("primaryColor").colorValue = Category == ShopItemCategory.BallSkin ? new Color(1f, 0.3f, 0.25f) : new Color(0.25f, 1f, 0.8f);
        item.FindPropertyRelative("secondaryColor").colorValue = Color.white;
        item.FindPropertyRelative("worldColor").colorValue = Category == ShopItemCategory.Theme ? new Color(0.04f, 0.12f, 0.18f) : Color.white;
        item.FindPropertyRelative("powerUp").objectReferenceValue = null;
        serializedCatalog.ApplyModifiedProperties();
        EditorUtility.SetDirty(catalog);
    }

    private bool HasDuplicateId(string id, int currentIndex)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        for (int i = 0; i < itemsProperty.arraySize; i++)
        {
            if (i == currentIndex)
                continue;

            SerializedProperty other = itemsProperty.GetArrayElementAtIndex(i);
            if (other.FindPropertyRelative("category").enumValueIndex == (int)Category && other.FindPropertyRelative("id").stringValue == id)
                return true;
        }

        return false;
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
