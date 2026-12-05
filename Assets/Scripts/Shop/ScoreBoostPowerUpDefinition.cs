using UnityEngine;

namespace Shop
{
    [CreateAssetMenu(menuName = "Shop/Power Ups/Score Boost", fileName = "ScoreBoostPowerUp")]
    public sealed class ScoreBoostPowerUpDefinition : PowerUpDefinition
    {
        [Min(2)] public int multiplier = 2;
        [Min(0.1f)] public float durationSeconds = 10f;

        public override IPowerUpStrategy CreateStrategy()
        {
            return new ScoreBoostStrategy(multiplier, durationSeconds);
        }

        public override float GetDurationSeconds()
        {
            return durationSeconds;
        }
    }
}
