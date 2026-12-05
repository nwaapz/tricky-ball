#if UNITY_EDITOR
using Shop;
using UnityEditor;

public sealed class RingThemesEditorWindow : ThemeCatalogEditorWindowBase
{
    protected override ShopItemCategory Category => ShopItemCategory.Theme;
    protected override string ThemeLabel => "Ring Theme";
    protected override string NewIdPrefix => "theme";

    [MenuItem("Tools/Shop/Ring Themes")]
    public static void ShowWindow()
    {
        GetWindow<RingThemesEditorWindow>("Ring Themes");
    }
}
#endif
