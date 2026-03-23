using UnityEngine;
using View.Button;

namespace View.UI.Menu
{
    public class MainMenuScreen : UIScreen
    {
        [SerializeField] private UIScreen _settingsScreen;
        [SerializeField] private UIScreen _privacyScreen;
        [SerializeField] private UIScreen _leaderboardScreen;
        [SerializeField] private UIScreen _shopScreen;

        [SerializeField] private Misc.SceneManagment.SceneLoader _sceneLoader;

        [SerializeField] private CustomButton _startGame;
        [SerializeField] private CustomButton _settings;
        [SerializeField] private CustomButton _leaderboard;
        [SerializeField] private CustomButton _privacy;
        [SerializeField] private CustomButton _shop;

        private void OnEnable()
        {
            _startGame.AddListener(OpenGame);
            _settings.AddListener(OpenOptions);
            _leaderboard.AddListener(OpenLeaderboard);
            _privacy.AddListener(OpenPrivacy);
            _shop.AddListener(OpenShop);
        }

        private void OnDisable()
        {
            _startGame.RemoveListener(OpenGame);
            _settings.RemoveListener(OpenOptions);
            _leaderboard.RemoveListener(OpenLeaderboard);
            _privacy.RemoveListener(OpenPrivacy);
            _shop.RemoveListener(OpenShop);
        }

        public override void StartScreen()
        {
            base.StartScreen();
        }

        private void OpenGame()
        {
            _sceneLoader.ChangeScene(Misc.Data.SceneConstants.GAME_SCENE);
            CloseScreen();
        }

        private void OpenOptions()
        {
            _settingsScreen.StartScreen();
        }

        private void OpenLeaderboard()
        {
            _leaderboardScreen.StartScreen();
        }

        private void OpenPrivacy()
        {
            _privacyScreen.StartScreen();
        }

        private void OpenShop()
        {
            _shopScreen.StartScreen();
        }
    }
}