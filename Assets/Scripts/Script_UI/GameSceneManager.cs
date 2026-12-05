using Enums;
using Shop;
using ScriptableObjects.GameEvents;
using ScriptableObjects.Services;
using TMPro;
using UnityEngine;

namespace UI
{
    public class GameSceneManager : MonoBehaviour
    {
        [SerializeField] private IntEvent OnScoreChanged;
        [SerializeField] private NullEvent OnGameEnded;
        [SerializeField] private NullEvent OnGameStarted;

        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI playerScoreText;
        [SerializeField] private TextMeshProUGUI playerHighScoreText;

        [Header("Gameplay Powerups")]
        [SerializeField] private Transform powerUpItemsContainer;
        [SerializeField] private PowerUpInGameItem powerUpItemPrefab;

        private int playerScore;
        private int playerHighScore;
        private bool highScoreSoundPlayed;

        private void Start()
        {
            playerNameText.text = PlayerPrefsSaveService.Main.Data.playerName;
            
            playerScore = 0;
            playerScoreText.text = "Score : 0";

            playerHighScore = PlayerPrefsSaveService.Main.Data.playerScore;
            playerHighScoreText.text = "HighScore : " + playerHighScore;

            // The first run starts directly from GameSceneAnimationManager.Start()
            // and does not raise OnGameStarted; populate the powerup bar here too.
            SpawnAvailablePowerUps();
        }

        private void OnEnable()
        {
            OnScoreChanged.OnEventRaised += OnScoreChange;
            OnGameStarted.OnEventRaised += OnGameStart;
            OnGameEnded.OnEventRaised += OnGameEnd;
        }

        private void OnDisable()
        {
            OnScoreChanged.OnEventRaised -= OnScoreChange;
            OnGameStarted.OnEventRaised -= OnGameStart;
            OnGameEnded.OnEventRaised -= OnGameEnd;
        }

        private void OnGameStart()
        {

            highScoreSoundPlayed = false;

            playerScore = 0;
            playerScoreText.text = "Score : 0";
            SpawnAvailablePowerUps();
        }

        private void OnGameEnd()
        {
            ClearPowerUpItems();
        }

        private void SpawnAvailablePowerUps()
        {
            ClearPowerUpItems();

            if (powerUpItemsContainer == null || powerUpItemPrefab == null)
                return;

            for (int i = 0; i < ShopService.Items.Count; i++)
            {
                Shop.ShopItemDefinition item = ShopService.Items[i];
                if (item == null || !item.IsPowerUp || ShopService.GetPowerUpCharges(item.id) <= 0)
                    continue;

                PowerUpInGameItem view = Instantiate(powerUpItemPrefab, powerUpItemsContainer);
                view.Bind(item);
            }
        }

        private void ClearPowerUpItems()
        {
            if (powerUpItemsContainer == null)
                return;

            for (int i = powerUpItemsContainer.childCount - 1; i >= 0; i--)
                Destroy(powerUpItemsContainer.GetChild(i).gameObject);
        }

        private void OnScoreChange(int score)
        {
            playerScore = score;
            playerScoreText.text = "Score : " + score;
            
            if (playerScore > playerHighScore)
            {
                playerHighScore = playerScore;
                PlayerPrefsSaveService.Main.Data.SetScore(playerHighScore);
                PlayerPrefsSaveService.Main.Save();
                playerHighScoreText.text = "HighScore : " + playerHighScore;
                
                if (!highScoreSoundPlayed)
                {
                    highScoreSoundPlayed = true;
                    AudioManger.AudioManager.Instance.PlaySFX(SoundType.HighScore);
                }
            }
        }

    }
}
