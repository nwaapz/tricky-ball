
using ScriptableObjects.GameEvents;
using ScriptableObjects.Services;
using Monetization;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GameOverPanelManager : MonoBehaviour
    {
       [SerializeField] private IntEvent OnScoreChanged;

       
       [SerializeField] private TextMeshProUGUI playerNameText;
       [SerializeField] private TextMeshProUGUI playerScoreText;
       [SerializeField] private TextMeshProUGUI playerHighScoreText;
       [SerializeField] private TextMeshProUGUI coinsEarnedText;
       [SerializeField] private TextMeshProUGUI totalCoinsText;
       

       void Start()
       {
           playerScoreText.text = "Score: " + 0;
           playerNameText.text = PlayerPrefsSaveService.Main.Data.playerName;
           playerHighScoreText.text ="HighScore : " +  PlayerPrefsSaveService.Main.Data.playerScore;
           UpdateTotalCoins(PlayerPrefsSaveService.Main.Data.coins);
           
       }

       private void OnEnable()
       {
           OnScoreChanged.OnEventRaised += OnScoreChange;
           CoinRewardService.RewardAwarded += OnRewardAwarded;
       }
       private void OnDisable()
       {
           OnScoreChanged.OnEventRaised -= OnScoreChange;
           CoinRewardService.RewardAwarded -= OnRewardAwarded;
       }

       private void OnScoreChange(int score)
       {
           playerScoreText.text = "Score : " + score;
            playerHighScoreText.text = "High Score : " + PlayerPrefsSaveService.Main.Data.playerScore;
       }

       private void OnRewardAwarded(RunRewardResult reward)
       {
           if (coinsEarnedText)
               coinsEarnedText.text = reward.coinsEarned.ToString();
           else if (playerHighScoreText)
               playerHighScoreText.text = $"HighScore : {PlayerPrefsSaveService.Main.Data.playerScore}\n{reward.coinsEarned}";

           UpdateTotalCoins(reward.totalCoins);
       }

       private void UpdateTotalCoins(int totalCoins)
       {
           if (totalCoinsText)
               totalCoinsText.text = totalCoins.ToString();
           else if (playerHighScoreText && CoinRewardService.LastReward != null)
               playerHighScoreText.text += $"\n{totalCoins}";
       }
   }
}
