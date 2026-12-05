using UnityEngine;

namespace Shop
{
    public static class ShopAppearanceService
    {
        public static void ApplyBallSkin(SpriteRenderer renderer)
        {
            if (!renderer)
                return;

            ShopItemDefinition skin = ShopService.EquippedBallSkin;
            if (skin == null)
                return;

            renderer.color = skin.primaryColor;
            SpriteRenderer[] children = renderer.GetComponentsInChildren<SpriteRenderer>();
            for (int i = 0; i < children.Length; i++)
                if (children[i] != renderer)
                    children[i].color = skin.secondaryColor;
        }

        public static void ApplyRingTheme(SpriteRenderer renderer)
        {
            if (!renderer)
                return;

            ShopItemDefinition theme = ShopService.EquippedTheme;
            if (theme != null)
                renderer.color = theme.primaryColor;
        }

        public static void ApplyObstacleTheme(GameObject obstacle)
        {
            if (!obstacle)
                return;

            ShopItemDefinition theme = ShopService.EquippedTheme;
            if (theme == null)
                return;

            SpriteRenderer[] renderers = obstacle.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
                renderers[i].color = theme.primaryColor;
        }

        public static void ApplyWorldTheme(Camera camera)
        {
            if (!camera)
                return;

            ShopItemDefinition theme = ShopService.EquippedTheme;
            if (theme != null && theme.worldColor.a > 0f)
                camera.backgroundColor = theme.worldColor;
        }
    }
}
