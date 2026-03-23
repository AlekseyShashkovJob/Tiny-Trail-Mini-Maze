using TMPro;
using UnityEngine;


namespace GameCore.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public static Camera MainCamera { get; private set; }

        public int CurrentScore { get; private set; }
        public int TotalScore { get; private set; }
        public int CurrentCoins { get; private set; }

        [SerializeField] private Level.LevelLoader _levelLoader;
        [SerializeField] private View.UIScreen _winScreen;
        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _starsText;

        private void Awake()
        {
            if (MainCamera == null)
                MainCamera = Camera.main;
                
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            LoadData();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void Start()
        {
            Time.timeScale = 1.0f;
            _levelLoader.LoadLevel(0);
            CurrentScore = 0;

            UpdateScoreUI();
        }

        public void AddScore(int amount)
        {
            CurrentScore += amount;
            SaveData();
            UpdateScoreUI();
        }

        public void AddCoins()
        {
            CurrentCoins++;
            SaveData();
            UpdateScoreUI();
        }

        public void RestartGame()
        {
            SaveData();
            _sceneLoader.ChangeScene(Misc.Data.SceneConstants.GAME_SCENE);
        }

        public void FinishGame()
        {
            Time.timeScale = 0.0f;
            TotalScore += CurrentScore;
            SaveData();

            _winScreen.StartScreen();
            CurrentScore = 0;
        }

        public void UpdateScoreUI()
        {
            _coinsText.text = $"{CurrentCoins}";
            _starsText.text = $"{CurrentScore}";
        }

        private void SaveData()
        {
            PlayerPrefs.SetInt(GameConstants.TOTAL_SCORE_KEY, TotalScore);
            PlayerPrefs.SetInt(GameConstants.CURRENT_COINS_KEY, CurrentCoins);
            PlayerPrefs.Save();
        }

        private void LoadData()
        {
            TotalScore = PlayerPrefs.GetInt(GameConstants.TOTAL_SCORE_KEY, 0);
            CurrentCoins = PlayerPrefs.GetInt(GameConstants.CURRENT_COINS_KEY, 0);
        }

        public void ResetCurrentLevelScore()
        {
            CurrentScore = 0;
            UpdateScoreUI();
        }
    }
}