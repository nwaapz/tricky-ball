#if UNITY_EDITOR
using Monetization;
using UnityEditor;
using UnityEngine;

public class MonetizationEditorWindow : EditorWindow
{
    private MonetizationConfig config;
    private Vector2 scrollPosition;

    [MenuItem("Tools/Monetization Settings")]
    public static void ShowWindow()
    {
        GetWindow<MonetizationEditorWindow>("Monetization");
    }

    private void OnEnable()
    {
        config = LoadOrCreateConfig();
    }

    private void OnGUI()
    {
        if (config == null)
        {
            EditorGUILayout.HelpBox("Unable to load MonetizationConfig.", MessageType.Error);
            return;
        }

        EditorGUILayout.LabelField("Monetization A/B Configuration", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Runtime uses the active variant when a run ends by obstacle death.", MessageType.Info);

        string[] ids = new string[config.variants.Count];
        for (int i = 0; i < config.variants.Count; i++)
            ids[i] = config.variants[i]?.id ?? "<empty>";

        int activeIndex = Mathf.Max(0, System.Array.IndexOf(ids, config.activeVariantId));
        if (ids.Length > 0)
        {
            int nextIndex = EditorGUILayout.Popup("Active Variant", activeIndex, ids);
            config.activeVariantId = config.variants[nextIndex].id;
        }

        if (GUILayout.Button("Add Variant"))
        {
            config.variants.Add(new MonetizationVariant { id = $"Variant {config.variants.Count + 1}" });
            EditorUtility.SetDirty(config);
        }

        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
        for (int i = 0; i < config.variants.Count; i++)
        {
            MonetizationVariant variant = config.variants[i];
            if (variant == null) continue;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField($"Variant {i + 1}", EditorStyles.boldLabel);
            variant.id = EditorGUILayout.TextField("ID", variant.id);
            variant.scoreStep = EditorGUILayout.IntField("Score Step", variant.scoreStep);
            variant.coinsPerScoreStep = EditorGUILayout.IntField("Coins per Step", variant.coinsPerScoreStep);
            variant.minimumCoins = EditorGUILayout.IntField("Minimum Coins", variant.minimumCoins);

            EditorGUILayout.LabelField("Milestones", EditorStyles.boldLabel);
            for (int j = 0; j < variant.milestones.Count; j++)
            {
                CoinMilestone milestone = variant.milestones[j];
                EditorGUILayout.BeginHorizontal();
                milestone.scoreThreshold = EditorGUILayout.IntField("Score", milestone.scoreThreshold);
                milestone.bonusCoins = EditorGUILayout.IntField("Bonus", milestone.bonusCoins);
                if (GUILayout.Button("Remove", GUILayout.Width(70)))
                {
                    variant.milestones.RemoveAt(j);
                    j--;
                }
                EditorGUILayout.EndHorizontal();
            }

            if (GUILayout.Button("Add Milestone"))
                variant.milestones.Add(new CoinMilestone());

            if (GUILayout.Button("Remove Variant"))
            {
                config.variants.RemoveAt(i);
                i--;
            }

            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        if (GUI.changed)
            EditorUtility.SetDirty(config);

        if (GUILayout.Button("Save Configuration"))
        {
            EditorUtility.SetDirty(config);
            AssetDatabase.SaveAssets();
        }
    }

    private static MonetizationConfig LoadOrCreateConfig()
    {
        const string folder = "Assets/ScriptableObjects/Monetization/Resources";
        const string path = folder + "/MonetizationConfig.asset";

        MonetizationConfig existing = AssetDatabase.LoadAssetAtPath<MonetizationConfig>(path);
        if (existing != null)
            return existing;

        if (!AssetDatabase.IsValidFolder("Assets/ScriptableObjects/Monetization"))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects", "Monetization");
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets/ScriptableObjects/Monetization", "Resources");

        MonetizationConfig created = CreateInstance<MonetizationConfig>();
        created.variants.Add(new MonetizationVariant { id = "Control" });
        AssetDatabase.CreateAsset(created, path);
        AssetDatabase.SaveAssets();
        return created;
    }
}
#endif
