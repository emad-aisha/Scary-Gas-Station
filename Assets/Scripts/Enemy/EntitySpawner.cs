using UnityEngine;

public class EntitySpawner : MonoBehaviour {
    [SerializeField] private EntityAI entityPrefab;
    [SerializeField] private CoverRoute[] routes;

    [SerializeField] private float minInterval;
    [SerializeField] private float maxInterval;

    private EntityAI current;
    private float spawnTimer;

    private void Start() {
        if (entityPrefab == null || routes == null || routes.Length == 0) {
            Debug.LogWarning("EntitySpawner on " + gameObject.name + " needs an entity prefab and at least one route.");
            enabled = false;
            return;
        }

        spawnTimer = NextInterval();
    }

    private void Update() {
        if (current != null) {
            return;
        }

        if (!CanSpawn()) {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f) {
            Spawn();
            spawnTimer = NextInterval();
        }
    }

    private void Spawn() {
        CoverRoute route = routes[Random.Range(0, routes.Length)];
        if (route == null || route.SpawnPoint == null) {
            Debug.LogWarning("A route in EntitySpawner is missing or it has no Spawn Point.");
            return;
        }

        current = Instantiate(entityPrefab, route.SpawnPoint.position, Quaternion.identity);
        current.SetRoute(route);
    }

    private float NextInterval() {
        float interval = Random.Range(minInterval, maxInterval);
        NightConfig config = GetConfig();
        if (config != null && config.entityAiLevel > 0) {
            interval /= config.entityAiLevel;
        }
                
        return interval;
    }

    private NightConfig GetConfig() {
        return NightManager.instance != null ? NightManager.instance.Config : null;
    }

    private bool CanSpawn() {
        NightConfig config = GetConfig();
        if (config == null) {
            return true;
        }
        return NightManager.instance.IsRunning && NightManager.instance.IsEntityActive && config.entityAiLevel > 0;
    }
}
