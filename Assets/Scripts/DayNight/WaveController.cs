using System;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    [SerializeField] private DayNightConfigSO _config;
    [SerializeField] private EnemySpawner[] _spawners;
    [SerializeField] private EnemySpawnerView[] _views;

    private readonly List<EnemySpawner> _activeSpawners = new();
    private readonly List<EnemySpawner> _finishedSpawners = new();
    private readonly List<EnemySpawnConfigSO> _enemyConfigs = new();

    private int _aliveEnemies;
    private bool _isWaveActive;

    public event Action WaveCompleted;

    private void OnEnable()
    {
        foreach (EnemySpawner spawner in _spawners)
        {
            if (spawner == null)
                continue;

            EnemySpawnerView view = FindView(spawner);

            if (view != null)
                view.Bind();
        }
    }

    private void OnDisable()
    {
        UnsubscribeAll();
    }

    private EnemySpawnerView FindView(EnemySpawner spawner)
    {
        if (_views == null)
            return null;

        foreach (EnemySpawnerView view in _views)
            if (view != null && view.Spawner == spawner)
                return view;

        return null;
    }

    public void StartWave(int waveIndex)
    {
        int typesCount = Mathf.Min(_config.GetEnemyTypesPerWave(waveIndex), _config.EnemyConfigs != null ? _config.EnemyConfigs.Length : 0);
        _enemyConfigs.Clear();
        _aliveEnemies = 0;

        for (int i = 0; i < typesCount; i++)
        {
            EnemySpawnConfigSO enemyConfig = _config.EnemyConfigs[i];

            if (enemyConfig != null && _enemyConfigs.Contains(enemyConfig) == false)
                _enemyConfigs.Add(enemyConfig);
        }

        foreach (EnemySpawner spawner in _spawners)
        {
            if (spawner == null || _enemyConfigs.Contains(spawner.Config) == false)
                continue;

            spawner.Spawned += OnEnemySpawned;
            spawner.EnemyDied += OnEnemyDied;
            spawner.SpawnFinished += OnSpawnFinished;

            _activeSpawners.Add(spawner);
        }

        _isWaveActive = true;

        foreach (EnemySpawner spawner in _activeSpawners)
        {
            EnemySpawnerView view = FindView(spawner);

            if (view != null)
                view.ShowInitialCount(spawner.Config != null ? spawner.Config.SpawnCount : 0);

            spawner.StartSpawning();
        }
    }

    private void OnEnemySpawned(Enemy enemy)
    {
        _aliveEnemies++;
    }

    private void OnEnemyDied(Enemy enemy)
    {
        _aliveEnemies--;
        TryCompleteWave();
    }

    private void OnSpawnFinished()
    {
        foreach (EnemySpawner spawner in _activeSpawners)
        {
            if (spawner.IsSpawnFinished && _finishedSpawners.Contains(spawner) == false)
                _finishedSpawners.Add(spawner);
        }

        TryCompleteWave();
    }

    private void TryCompleteWave()
    {
        if (_isWaveActive == false || _aliveEnemies > 0 || _finishedSpawners.Count < _activeSpawners.Count)
            return;

        _isWaveActive = false;
        UnsubscribeAll();

        WaveCompleted?.Invoke();
    }

    private void UnsubscribeAll()
    {
        foreach (EnemySpawner spawner in _activeSpawners)
        {
            spawner.Spawned -= OnEnemySpawned;
            spawner.EnemyDied -= OnEnemyDied;
            spawner.SpawnFinished -= OnSpawnFinished;
        }

        _activeSpawners.Clear();
        _finishedSpawners.Clear();
        _enemyConfigs.Clear();
        _isWaveActive = false;
    }
}
