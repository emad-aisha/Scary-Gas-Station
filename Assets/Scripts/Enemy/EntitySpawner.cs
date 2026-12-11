using UnityEngine;

public class EntitySpawner : MonoBehaviour {
    [SerializeField] private EntityAI entityPrefab;
    [SerializeField] private CoverRoute[] routes;

    [SerializeField] private float minInterval;
    [SerializeField] private float maxInterval;

    private EntityAI current;
    private float spawnTimer;

    private void Start() 
    {
        if (entityPrefab == null || routes == null || routes.Length == 0) 
        {
            Debug.LogWarning("EntitySpawner on " + gameObject.name + " needs an entity prefab and at least one route.");
            enabled = false;
            return;
        }

        spawnTimer = NextInterval();
    }

    private void Update() 
    {
        if (current != null) 
        {
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f) 
        {
            Spawn();
            spawnTimer = NextInterval();
        }
    }

    private void Spawn() 
    {
        CoverRoute route = routes[Random.Range(0, routes.Length)];
        if (route == null || route.SpawnPoint == null) 
        {
            Debug.LogWarning("A route in EntitySpawner is missing or it has no Spawn Point.");
            return;
        }

        current = Instantiate(entityPrefab, route.SpawnPoint.position, Quaternion.identity);
        current.SetRoute(route);
    }

    private float NextInterval() 
    {
        return Random.Range(minInterval, maxInterval);
    }
}
