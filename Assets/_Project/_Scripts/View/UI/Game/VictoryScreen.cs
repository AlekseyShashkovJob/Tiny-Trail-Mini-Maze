using UnityEngine;
using TMPro;
using View.Button;
using System;

namespace View.UI.Game
{
    public class VictoryScreen : UIScreen
    {
        [SerializeField] private CustomButton _home;
        [SerializeField] private CustomButton _menu;
        [SerializeField] private CustomButton _restart;

        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;

        [SerializeField] private TMP_Text _starsText;
        [SerializeField] private TMP_Text _totalScoreText;
        [SerializeField] private TMP_Text _currentCoins;

        private void OnEnable()
        {
            _home.AddListener(BackToMenu);
            _menu.AddListener(LoadNextLevel);
            _restart.AddListener(Restart);
        }

        private void OnDisable()
        {
            _home.RemoveListener(BackToMenu);
            _menu.RemoveListener(LoadNextLevel);
            _restart.RemoveListener(Restart);
        }

        public override void StartScreen()
        {
            base.StartScreen();

            _starsText.text = $"{GameCore.Core.GameManager.Instance.CurrentScore}";
            _totalScoreText.text = $"{GameCore.Core.GameManager.Instance.TotalScore}";
            _currentCoins.text = $"{GameCore.Core.GameManager.Instance.CurrentCoins}";
        }

        private void BackToMenu()
        {
            Time.timeScale = 1.0f;
            _sceneLoader.ChangeScene(Misc.Data.SceneConstants.MENU_SCENE);
            CloseScreen();
        }

        private void LoadNextLevel()
        {
            Time.timeScale = 1.0f;
            GameCore.Level.LevelLoader.Instance.LoadNextLevel();
            CloseScreen();
        }

        private void Restart()
        {
            Time.timeScale = 1.0f;
            GameCore.Core.GameManager.Instance.ResetCurrentLevelScore();
            GameCore.Level.LevelLoader.Instance.ReloadCurrentLevel();

            CloseScreen();
        }
    }
}