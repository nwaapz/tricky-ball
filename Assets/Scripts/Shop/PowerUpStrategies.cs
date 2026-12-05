namespace Shop
{
    public sealed class ScoreBoostStrategy : IPowerUpStrategy
    {
        private readonly int _multiplier;
        private readonly float _durationSeconds;

        public ScoreBoostStrategy(int multiplier, float durationSeconds)
        {
            _multiplier = multiplier;
            _durationSeconds = durationSeconds;
        }

        public void Apply(PowerUpRuntimeContext context)
        {
            context.AddScoreMultiplier(_multiplier, _durationSeconds);
        }
    }

    public sealed class ShieldStrategy : IPowerUpStrategy
    {
        public void Apply(PowerUpRuntimeContext context)
        {
            context.AddShield();
        }
    }

    public sealed class ClearThreatsStrategy : IPowerUpStrategy
    {
        public void Apply(PowerUpRuntimeContext context)
        {
            context.ClearThreats();
        }
    }
}
