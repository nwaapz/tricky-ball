using System;
using System.Collections.Generic;
using UnityEngine;

namespace Monetization
{
    [Serializable]
    public class CoinMilestone
    {
        public int scoreThreshold;
        public int bonusCoins;
    }

    [Serializable]
    public class MonetizationVariant
    {
        public string id = "Control";
        public int scoreStep = 10;
        public int coinsPerScoreStep = 1;
        public int minimumCoins;
        public List<CoinMilestone> milestones = new();

        public int CalculateReward(int score)
        {
            int reward = minimumCoins;

            if (scoreStep > 0 && coinsPerScoreStep > 0)
                reward += score / scoreStep * coinsPerScoreStep;

            foreach (CoinMilestone milestone in milestones)
            {
                if (milestone != null && score >= milestone.scoreThreshold)
                    reward += Mathf.Max(0, milestone.bonusCoins);
            }

            return Mathf.Max(0, reward);
        }
    }

    [CreateAssetMenu(menuName = "Monetization/Monetization Config", fileName = "MonetizationConfig")]
    public class MonetizationConfig : ScriptableObject
    {
        public string activeVariantId = "Control";
        public List<MonetizationVariant> variants = new();

        private static MonetizationConfig _main;

        public static MonetizationConfig Main
        {
            get
            {
                if (_main == null)
                    _main = Resources.Load<MonetizationConfig>("MonetizationConfig");

                return _main;
            }
        }

        public MonetizationVariant ActiveVariant
        {
            get
            {
                foreach (MonetizationVariant variant in variants)
                {
                    if (variant != null && variant.id == activeVariantId)
                        return variant;
                }

                return variants.Count > 0 ? variants[0] : null;
            }
        }

        public static int CalculateCoins(int score)
        {
            MonetizationConfig config = Main;
            MonetizationVariant variant = config?.ActiveVariant;

            if (variant == null)
                return Mathf.Max(0, score / 10);

            return variant.CalculateReward(Mathf.Max(0, score));
        }
    }
}
