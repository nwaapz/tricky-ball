#if UNITY_EDITOR
using Shop;
using UnityEditor;

public sealed class PlayerThemesEditorWindow : ThemeCatalogEditorWindowBase
{
    protected override ShopItemCategory Category => ShopItemCategory.BallSkin;
    protected override string ThemeLabel => "Player Theme";
    protected override string NewIdPrefix => "ball";

    [MenuItem("Tools/Shop/Player Themes")]
    public static void ShowWindow()
    {
        GetWindow<PlayerThemesEditorWindow>("Player Themes");
    }
}
#endif
