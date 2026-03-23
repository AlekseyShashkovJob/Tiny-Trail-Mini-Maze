using UnityEngine;

namespace GameCore.Level
{
    public class LevelLoader : MonoBehaviour
    {
        public static LevelLoader Instance { get; private set; }

        public LevelData CurrentLevelData => IsValidIndex(_currentLevel) ? _levelDataAssets[_currentLevel] : null;

        [SerializeField] private LevelData[] _levelDataAssets;
        [SerializeField] private LevelConstructor _levelConstructor;

        private int _currentLevel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void LoadLevel(int index)
        {
            if (!IsValidIndex(index))
            {
                Debug.LogError($"Invalid level index: {index}");
                return;
            }

            _currentLevel = index;
            _levelConstructor.BuildLevel(_levelDataAssets[index]);
            Core.GameManager.Instance.UpdateScoreUI();
        }

        public void LoadNextLevel()
        {
            int next = _currentLevel + 1;

            if (!IsValidIndex(next))
            {
                Debug.Log("All levels complete!");
                Core.GameManager.Instance.RestartGame();
                return;
            }

            Time.timeScale = 1.0f;
            LoadLevel(next);
        }

        private bool IsValidIndex(int index) => index >= 0 && index < _levelDataAssets.Length;

        public void ReloadCurrentLevel()
        {
            if (!IsValidIndex(_currentLevel))
            {
                Debug.LogError($"Invalid level index: {_currentLevel}");
                return;
            }

            Time.timeScale = 1.0f;
            _levelConstructor.BuildLevel(_levelDataAssets[_currentLevel]);
            Core.GameManager.Instance.UpdateScoreUI();
        }
    }
}