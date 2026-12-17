using UnityEngine;

[CreateAssetMenu(fileName = "DayNightConfig", menuName = "Game/DayNight Config")]
public class DayNightConfigSO : ScriptableObject
{
    [Header("Время дня, сек (для тестов можно менять на лету)")]
    [SerializeField] private float _dayDuration = 30f;
    [SerializeField] private int _waveCount = 10;
    [SerializeField] private EnemySpawnConfigSO[] _enemyConfigs;
    [SerializeField] private int[] _enemyTypesPerWave = { 1, 1, 2, 2, 3, 3, 4, 4, 5, 5 };

    public float DayDuration => _dayDuration;
    public int WaveCount => _waveCount;
    public EnemySpawnConfigSO[] EnemyConfigs => _enemyConfigs;

    public void SetDayDuration(float seconds)
    {
        _dayDuration = Mathf.Max(1f, seconds);
    }

    public void SetEnemyTypesPerWave(int[] enemyTypesPerWave)
    {
        _enemyTypesPerWave = enemyTypesPerWave ?? new int[0];
    }

    public int GetEnemyTypesPerWave(int waveIndex)
    {
        if (_enemyTypesPerWave == null || _enemyTypesPerWave.Length == 0)
            return 1;

        return _enemyTypesPerWave[Mathf.Min(waveIndex, _enemyTypesPerWave.Length - 1)];
    }
}
