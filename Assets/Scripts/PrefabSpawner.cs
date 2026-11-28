using UnityEngine;

namespace Lab1
{
    /// <summary>
    /// Створює екземпляр префаба деталі перед камерою за клавішею F
    /// (Instantiate під час виконання). Кількість екземплярів обмежена.
    /// </summary>
    public class PrefabSpawner : MonoBehaviour
    {
        public GameObject prefab;
        public Transform spawnOrigin;
        public float spawnDistance = 1.5f;
        public float launchSpeed = 2f;
        public int maxSpawned = 25;

        int spawned;

        void Update()
        {
            if (prefab == null || spawnOrigin == null || !InputAdapter.Spawn()) return;
            if (spawned >= maxSpawned)
            {
                EventLog.Info($"Ліміт {maxSpawned} деталей досягнуто");
                return;
            }

            Vector3 pos = spawnOrigin.position + spawnOrigin.forward * spawnDistance;
            var go = Instantiate(prefab, pos, Quaternion.Euler(0f, spawnOrigin.eulerAngles.y, 0f));
            go.name = $"{prefab.name}_{++spawned:00}";
            if (go.TryGetComponent(out Rigidbody rb))
                rb.linearVelocity = spawnOrigin.forward * launchSpeed;
            EventLog.Info($"Створено {go.name} з префаба");
        }
    }
}
