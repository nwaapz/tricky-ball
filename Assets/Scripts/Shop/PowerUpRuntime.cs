using System;
using System.Collections.Generic;

namespace Shop
{
    public sealed class PowerUpRuntimeContext
    {
        private readonly List<TimedScoreModifier> _scoreModifiers = new List<TimedScoreModifier>();
        private int _shieldCharges;
        private readonly Action _clearThreatsAction;

        public PowerUpRuntimeContext(Action clearThreatsAction)
        {
            _clearThreatsAction = clearThreatsAction;
        }

        public int ScoreMultiplier
        {
            get
            {
                int multiplier = 1;
                for (int i = 0; i < _scoreModifiers.Count; i++)
                    multiplier *= _scoreModifiers[i].multiplier;
                return multiplier;
            }
        }

        public bool HasShield => _shieldCharges > 0;

        public void AddScoreMultiplier(int multiplier, float durationSeconds)
        {
            if (multiplier > 1 && durationSeconds > 0f)
                _scoreModifiers.Add(new TimedScoreModifier(multiplier, durationSeconds));
        }

        public void AddShield()
        {
            _shieldCharges++;
        }

        public bool TryConsumeShield()
        {
            if (_shieldCharges <= 0)
                return false;

            _shieldCharges--;
            return true;
        }

        public void ClearThreats()
        {
            _clearThreatsAction?.Invoke();
        }

        public void Tick(float deltaTime)
        {
            for (int i = _scoreModifiers.Count - 1; i >= 0; i--)
            {
                _scoreModifiers[i].remainingSeconds -= deltaTime;
                if (_scoreModifiers[i].remainingSeconds <= 0f)
                    _scoreModifiers.RemoveAt(i);
            }
        }

        private sealed class TimedScoreModifier
        {
            public readonly int multiplier;
            public float remainingSeconds;

            public TimedScoreModifier(int multiplier, float durationSeconds)
            {
                this.multiplier = multiplier;
                remainingSeconds = durationSeconds;
            }
        }
    }

    public interface IPowerUpStrategy
    {
        void Apply(PowerUpRuntimeContext context);
    }

    public static class PowerUpRuntimeService
    {
        public static PowerUpRuntimeContext Current { get; private set; }

        public static void BeginRun(Action clearThreatsAction)
        {
            Current = new PowerUpRuntimeContext(clearThreatsAction);
        }

        public static void EndRun()
        {
            Current = null;
        }

        public static bool TryActivate(string itemId)
        {
            return Current != null && ShopService.TryActivatePowerUp(itemId, Current);
        }

        public static bool TryActivateForTesting(string itemId)
        {
            return Current != null && ShopService.TryApplyPowerUpForTesting(itemId, Current);
        }
    }
}
