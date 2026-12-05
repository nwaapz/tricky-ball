using UnityEngine;

namespace Shop
{
    [CreateAssetMenu(menuName = "Shop/Power Ups/Clear Threats", fileName = "ClearThreatsPowerUp")]
    public sealed class ClearThreatsPowerUpDefinition : PowerUpDefinition
    {
        public override IPowerUpStrategy CreateStrategy()
        {
            return new ClearThreatsStrategy();
        }
    }
}
