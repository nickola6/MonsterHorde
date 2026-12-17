using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    [SerializeField] private ResourcePool _pool;
    [SerializeField] private Transform _spawnPoints;
    [SerializeField] private int _minSpawnCount = 1;
    [SerializeField] private int _maxSpawnCount = 12;

    private readonly Dictionary<Resource, Transform> _spawnedResources = new();
    private readonly List<Transform> _points = new();
    private readonly List<int> _indices = new();

    private void Awake()
    {
        for (int i = 0; i < _spawnPoints.childCount; i++)
            _points.Add(_spawnPoints.GetChild(i));
    }

    private void OnDestroy()
    {
        foreach (Resource resource in _spawnedResources.Keys)
            resource.Died -= OnResourceDied;

        _spawnedResources.Clear();
    }

    public void SpawnRandom()
    {
        ClearAll();
        _indices.Clear();

        for (int i = 0; i < _points.Count; i++)
            _indices.Add(i);

        int count = Mathf.Clamp(Random.Range(_minSpawnCount, _maxSpawnCount + 1), 0, _points.Count);

        for (int i = 0; i < count; i++)
        {
            int randomIndex = Random.Range(i, _indices.Count);
            int chosenIndex = _indices[randomIndex];
            _indices[randomIndex] = _indices[i];
            _indices[i] = chosenIndex;
            Transform point = _points[chosenIndex];

            ResourceSpawnConfigSO config = _pool.GetRandomConfig();
            Resource resource = _pool.Get(config, point);

            _spawnedResources.Add(resource, point);
            resource.Died += OnResourceDied;
        }
    }

    public void ClearAll()
    {
        foreach (Resource resource in _spawnedResources.Keys)
        {
            resource.Died -= OnResourceDied;
            _pool.Release(resource);
        }

        _spawnedResources.Clear();
    }

    private void OnResourceDied(Resource resource)
    {
        resource.Died -= OnResourceDied;
        _spawnedResources.Remove(resource);
        _pool.Release(resource);
    }
}
