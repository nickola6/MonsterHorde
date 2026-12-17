using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private const float MinSpawnInterval = 1f;

    [SerializeField] private EnemySpawnConfigSO _config;
    [SerializeField] private EnemyPool _pool;
    [SerializeField] private Player _player;

    private readonly HashSet<Enemy> _spawnedEnemies = new();
    private Coroutine _spawnRoutine;
    private bool _isSpawnFinished;
    private int _remainingToSpawn;

    public event Action<Enemy> Spawned;
    public event Action<Enemy> EnemyDied;
    public event Action SpawnFinished;

    public bool IsSpawnFinished => _isSpawnFinished;
    public int RemainingToSpawn => _remainingToSpawn;
    public EnemySpawnConfigSO Config => _config;

    private void OnDisable()
    {
        StopSpawning();
    }

    private void OnDestroy()
    {
        foreach (Enemy enemy in _spawnedEnemies)
            enemy.Died -= OnEnemyDied;

        _spawnedEnemies.Clear();
    }

    public void StartSpawning()
    {
        if (_spawnRoutine != null)
            return;

        _remainingToSpawn = _config.SpawnCount;
        _isSpawnFinished = false;
        _spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        if (_spawnRoutine == null)
            return;

        StopCoroutine(_spawnRoutine);
        _spawnRoutine = null;
    }

    private IEnumerator SpawnRoutine()
    {
        yield return new WaitForSeconds(_config.StartDelay);

        for (int i = 0; i < _config.SpawnCount; i++)
        {
            Enemy enemy = _pool.Get(_config, transform);

            _spawnedEnemies.Add(enemy);
            enemy.Died += OnEnemyDied;
            enemy.Initialize(_player);

            _remainingToSpawn--;
            Spawned?.Invoke(enemy);

            if (i < _config.SpawnCount - 1)
                yield return new WaitForSeconds(Mathf.Max(_config.SpawnInterval, MinSpawnInterval));
        }

        _spawnRoutine = null;
        _isSpawnFinished = true;

        SpawnFinished?.Invoke();
    }

    private void OnEnemyDied(Enemy enemy)
    {
        enemy.Died -= OnEnemyDied;
        _spawnedEnemies.Remove(enemy);
        _pool.Release(enemy);

        EnemyDied?.Invoke(enemy);
    }
}
