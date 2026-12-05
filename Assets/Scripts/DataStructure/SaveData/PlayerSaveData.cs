using System;
using System.Collections.Generic;

namespace DataStructure.SaveData
{
    [Serializable]
    public class ShopPowerUpCharge
    {
        public string itemId;
        public int charges;
    }

    [Serializable]
    public partial class PlayerSaveData
    {
        public string playerName = "Honey Drops";
        public bool firstLogin;
        public int playerScore = 5000;
        public int playerRank = 4510;
        public int coins;

        // Shop state is kept in the existing player save so purchases survive a restart.
        public List<string> unlockedShopItemIds = new List<string>();
        public string equippedBallSkinId;
        public string equippedThemeId;
        public List<ShopPowerUpCharge> powerUpCharges = new List<ShopPowerUpCharge>();

        public void SetIdentity(string name, bool hasCompletedFirstLogin)
        {
            playerName = string.IsNullOrWhiteSpace(name) ? "Honey Drops" : name;
            firstLogin = hasCompletedFirstLogin;
        }

        public void SetLeaderboardRank(int rank)
        {
            playerRank = rank;
        }

        public void SetScore(int score)
        {
            if (score > playerScore)
                playerScore = score;
        }

        public void AddCoins(int amount)
        {
            if (amount > 0)
                coins += amount;
        }

        public bool HasUnlockedShopItem(string itemId)
        {
            return !string.IsNullOrEmpty(itemId) && unlockedShopItemIds != null && unlockedShopItemIds.Contains(itemId);
        }

        public void UnlockShopItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                return;

            if (unlockedShopItemIds == null)
                unlockedShopItemIds = new List<string>();

            if (!unlockedShopItemIds.Contains(itemId))
                unlockedShopItemIds.Add(itemId);
        }

        public bool TrySpendCoins(int amount)
        {
            if (amount < 0 || coins < amount)
                return false;

            coins -= amount;
            return true;
        }

        public int GetPowerUpCharges(string itemId)
        {
            if (string.IsNullOrEmpty(itemId) || powerUpCharges == null)
                return 0;

            for (int i = 0; i < powerUpCharges.Count; i++)
                if (powerUpCharges[i].itemId == itemId)
                    return Math.Max(0, powerUpCharges[i].charges);

            return 0;
        }

        public void AddPowerUpCharge(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                return;

            if (powerUpCharges == null)
                powerUpCharges = new List<ShopPowerUpCharge>();

            for (int i = 0; i < powerUpCharges.Count; i++)
            {
                if (powerUpCharges[i].itemId == itemId)
                {
                    powerUpCharges[i].charges++;
                    return;
                }
            }

            powerUpCharges.Add(new ShopPowerUpCharge { itemId = itemId, charges = 1 });
        }

        public bool TryConsumePowerUpCharge(string itemId)
        {
            if (GetPowerUpCharges(itemId) <= 0)
                return false;

            for (int i = 0; i < powerUpCharges.Count; i++)
            {
                if (powerUpCharges[i].itemId == itemId)
                {
                    powerUpCharges[i].charges--;
                    return true;
                }
            }

            return false;
        }

    }
}
