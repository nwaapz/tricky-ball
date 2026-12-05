using UnityEngine;

namespace Shop
{
    [CreateAssetMenu(menuName = "Shop/Power Ups/Shield", fileName = "ShieldPowerUp")]
    public sealed class ShieldPowerUpDefinition : PowerUpDefinition
    {
        public override IPowerUpStrategy CreateStrategy()
        {
            return new ShieldStrategy();
        }
    }
}
