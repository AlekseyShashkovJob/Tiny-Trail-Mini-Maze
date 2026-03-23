using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Level
{
    public class GameObjectPool
    {
        private readonly GameObject prefab;
        private readonly Queue<GameObject> pool = new();
        private readonly Transform parent;

        public GameObjectPool(GameObject prefab, int initialSize, Transform parent = null)
        {
            this.prefab = prefab;
            this.parent = parent;
            for (int i = 0; i < initialSize; i++)
            {
                var obj = Object.Instantiate(prefab, parent);
                obj.SetActive(false);
                pool.Enqueue(obj);
            }
        }

        public GameObject Get()
        {
            if (pool.Count > 0)
            {
                var obj = pool.Dequeue();
                obj.SetActive(true);
                return obj;
            }

            var newObj = Object.Instantiate(prefab, parent);
            newObj.SetActive(true);
            return newObj;
        }

        public void Return(GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(parent);

            if (!pool.Contains(obj))
                pool.Enqueue(obj);
        }
    }
}