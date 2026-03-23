using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Level
{
    public class LevelConstructor : MonoBehaviour
    {
        [SerializeField] private GameObject _playerPrefab;
        [SerializeField] private GameObject _wallPrefab;
        [SerializeField] private GameObject _coinPrefab;
        [SerializeField] private GameObject _keyPrefab;
        [SerializeField] private GameObject _doorPrefab;

        [SerializeField] private Transform _gameSpace;

        private GameObjectPool _playerPool;
        private GameObjectPool _wallPool;
        private GameObjectPool _coinPool;
        private GameObjectPool _keyPool;
        private GameObjectPool _doorPool;

        private readonly List<GameObject> _spawnedObjects = new();
        private Vector2 _cellSize;

        private void Awake()
        {
            _playerPool = new GameObjectPool(_playerPrefab, 1, _gameSpace);
            _wallPool = new GameObjectPool(_wallPrefab, 20, _gameSpace);
            _coinPool = new GameObjectPool(_coinPrefab, 5, _gameSpace);
            _keyPool = new GameObjectPool(_keyPrefab, 2, _gameSpace);
            _doorPool = new GameObjectPool(_doorPrefab, 2, _gameSpace);
        }

        public void ClearLevel()
        {
            foreach (var obj in _spawnedObjects)
            {
                if (obj == null) continue;

                if (obj.name.StartsWith(_playerPrefab.name)) _playerPool.Return(obj);
                else if (obj.name.StartsWith(_wallPrefab.name)) _wallPool.Return(obj);
                else if (obj.name.StartsWith(_coinPrefab.name)) _coinPool.Return(obj);
                else if (obj.name.StartsWith(_keyPrefab.name)) _keyPool.Return(obj);
                else if (obj.name.StartsWith(_doorPrefab.name)) _doorPool.Return(obj);
                else Debug.LogWarning("Unknown pooled object: " + obj.name);
            }

            _spawnedObjects.Clear();
        }

        public void BuildLevel(LevelData levelData)
        {
            ClearLevel();

            Vector2Int gridSize = levelData.gridSize;
            Vector2 spaceSize = GetGameSpaceSize();

            _cellSize = new Vector2(spaceSize.x / gridSize.x, spaceSize.y / gridSize.y);
            Vector2 bottomLeft = -spaceSize * 0.5f;

            SpawnAt(_playerPool, levelData.playerStartPosition, bottomLeft, false);

            foreach (var pos in levelData.wallPositions)
                SpawnAt(_wallPool, Vector2Int.RoundToInt(pos), bottomLeft);

            foreach (var pos in levelData.coinPositions)
                SpawnAt(_coinPool, Vector2Int.RoundToInt(pos), bottomLeft);

            foreach (var pos in levelData.keyPositions)
                SpawnAt(_keyPool, Vector2Int.RoundToInt(pos), bottomLeft);

            foreach (var pos in levelData.doorPositions)
                SpawnAt(_doorPool, Vector2Int.RoundToInt(pos), bottomLeft);

            ResetPlayerLevelData();
        }

        private void SpawnAt(GameObjectPool pool, Vector2Int gridPos, Vector2 bottomLeft, bool scaleToCell = true)
        {
            Vector3 localPos = new Vector3(
                bottomLeft.x + (gridPos.x + 0.5f) * _cellSize.x,
                bottomLeft.y + (gridPos.y + 0.5f) * _cellSize.y,
                0f
            );

            GameObject obj = pool.Get();
            obj.transform.SetParent(_gameSpace);
            obj.transform.localPosition = localPos;

            if (scaleToCell)
                ScaleToCell(obj);

            if (!_spawnedObjects.Contains(obj))
                _spawnedObjects.Add(obj);
        }

        private void ScaleToCell(GameObject obj)
        {
            obj.transform.localScale = Vector3.one;

            Vector2 objSize = GetObjectLocalSize(obj);
            if (objSize.x <= 0f || objSize.y <= 0f) return;

            float scaleX = _cellSize.x / objSize.x;
            float scaleY = _cellSize.y / objSize.y;
            float scale = Mathf.Min(scaleX, scaleY);

            obj.transform.localScale = new Vector3(scale, scale, 1f);
        }

        private Vector2 GetObjectLocalSize(GameObject obj)
        {
            var circle = obj.GetComponent<CircleCollider2D>();
            if (circle != null)
            {
                float d = circle.radius * 2f;
                return new Vector2(d, d);
            }

            var box = obj.GetComponent<BoxCollider2D>();
            if (box != null)
                return box.size;

            var capsule = obj.GetComponent<CapsuleCollider2D>();
            if (capsule != null)
                return capsule.size;

            var sr = obj.GetComponentInChildren<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
                return sr.sprite.bounds.size;

            return Vector2.zero;
        }

        private Vector2 GetGameSpaceSize()
        {
            if (_gameSpace.TryGetComponent<RectTransform>(out var rect))
                return rect.rect.size;

            return new Vector2(_gameSpace.localScale.x, _gameSpace.localScale.y);
        }

        private void ResetPlayerLevelData()
        {
            foreach (var obj in _spawnedObjects)
            {
                if (obj == null) continue;
                if (obj.name.StartsWith(_playerPrefab.name))
                {
                    var playerController = obj.GetComponent<GameCore.Player.PlayerController>();
                    if (playerController != null)
                    {
                        playerController.ResetLevelData();
                    }
                    break;
                }
            }
        }
    }
}