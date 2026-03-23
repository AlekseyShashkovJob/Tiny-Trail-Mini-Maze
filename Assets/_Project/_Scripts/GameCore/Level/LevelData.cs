using UnityEngine;
using System.Collections.Generic;

namespace GameCore.Level
{
    [CreateAssetMenu(fileName = "Level_", menuName = "Game/Level Data")]
    public class LevelData : ScriptableObject
    {
        public Vector2Int gridSize = new Vector2Int(5, 9);
        public Vector2Int playerStartPosition;
        public List<Vector2> wallPositions;
        public List<Vector2> coinPositions;
        public List<Vector2> keyPositions;
        public List<Vector2> doorPositions;
    }
}