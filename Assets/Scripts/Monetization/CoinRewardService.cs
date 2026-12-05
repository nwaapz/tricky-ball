using System;
using DataStructure.SaveData;
using ScriptableObjects.Services;

namespace Monetization
{
    public static class CoinRewardService
    {
        public static event Action<RunRewardResult> RewardAwarded;

        public static RunRewardResult LastReward { get; private set; }
        private static bool _rewardAwardedForRun;

        public static void BeginRun()
        {
            _rewardAwardedForRun = false;
            LastReward = null;
        }

        public static RunRewardResult AwardForRun(int runScore)
        {
            if (_rewardAwardedForRun)
                return LastReward;

            int coinsEarned = MonetizationConfig.CalculateCoins(runScore);
            PlayerSaveData saveData = PlayerPrefsSaveService.Main.Data;
            saveData.AddCoins(coinsEarned);
            PlayerPrefsSaveService.Main.Save();

            LastReward = new RunRewardResult
            {
                runScore = runScore,
                coinsEarned = coinsEarned,
                totalCoins = saveData.coins
            };

            _rewardAwardedForRun = true;
            RewardAwarded?.Invoke(LastReward);
            return LastReward;
        }
    }
}
