using System;
using System.Globalization;
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    private const string DayDurationArg = "-dayDuration=";

    [SerializeField] private DayNightConfigSO _config;
    [SerializeField] private WaveController _waveController;
    [SerializeField] private ResourceSpawner _resourceSpawner;
    [SerializeField] private TrapCrafter _trapCrafter;
    [SerializeField] private TrapCraftingPoint[] _trapPoints;
    [SerializeField] private GameObject _damageWeapon;
    [SerializeField] private GameObject _harvestWeapon;
    [SerializeField] private NightLight _nightLight;
    [SerializeField] private float _timeScale = 1f;

    private DayNightPhase _phase;
    private float _dayTimeLeft;
    private int _currentWave;
    private int _sentSeconds;
    private bool _isLevelCompleted;

    public event Action<DayNightPhase> PhaseChanged;
    public event Action<int, int> WaveChanged;
    public event Action<float> DayTimerChanged;
    public event Action LevelCompleted;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ApplyDayDurationArg()
    {
        float value = ParseDayDurationArg();

        if (value <= 0f)
            return;

        DayNightCycle[] cycles = FindObjectsOfType<DayNightCycle>();

        foreach (DayNightCycle cycle in cycles)
            cycle.SetDayDuration(value);
    }

    private static float ParseDayDurationArg()
    {
        string[] args = Environment.GetCommandLineArgs();

        foreach (string arg in args)
            if (TryParseDayDuration(arg, out float value))
                return value;

        return 0f;
    }

    private static bool TryParseDayDuration(string arg, out float value)
    {
        value = 0f;

        if (arg == null || arg.StartsWith(DayDurationArg) == false)
            return false;

        return float.TryParse(arg.Substring(DayDurationArg.Length), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && value > 0f;
    }

    public DayNightPhase Phase => _phase;
    public int CurrentWave => _currentWave;
    public int MaxWaves => _config.WaveCount;
    public float DayTimeLeft => _dayTimeLeft;
    public float TimeScale => _timeScale;

    public void SetTimeScale(float timeScale)
    {
        _timeScale = timeScale > 0f ? timeScale : 1f;
    }

    public void SetDayTimeLeft(float seconds)
    {
        if (_phase != DayNightPhase.Day)
            return;

        _dayTimeLeft = Mathf.Max(0f, seconds);
        NotifyTimer();
    }

    public void SetDayDuration(float seconds)
    {
        _config.SetDayDuration(seconds);
    }

    private void OnEnable()
    {
        _waveController.WaveCompleted += OnWaveCompleted;
    }

    private void Start()
    {
        _resourceSpawner.SpawnRandom();
        StartDay();
    }

    private void Update()
    {
        if (_phase != DayNightPhase.Day || _isLevelCompleted)
            return;

        _dayTimeLeft = Mathf.Max(0f, _dayTimeLeft - Time.deltaTime * _timeScale);

        NotifyTimer();

        if (_dayTimeLeft <= 0f)
            StartNight();
    }

    private void OnDisable()
    {
        _waveController.WaveCompleted -= OnWaveCompleted;
    }

    private void StartDay()
    {
        _phase = DayNightPhase.Day;
        _dayTimeLeft = _config.DayDuration;
        _sentSeconds = -1;

        _trapCrafter.SetDayPhase(true);
        SetWeapons(isHarvest: true);
        SetNight(isNight: false);
        PhaseChanged?.Invoke(_phase);

        NotifyTimer();
    }

    private void StartNight()
    {
        _currentWave++;
        _phase = DayNightPhase.Night;
        _resourceSpawner.ClearAll();

        foreach (TrapCraftingPoint point in _trapPoints)
            point.Restore();

        _trapCrafter.SetDayPhase(false);
        SetWeapons(isHarvest: false);
        SetNight(isNight: true);

        PhaseChanged?.Invoke(_phase);
        WaveChanged?.Invoke(_currentWave, MaxWaves);

        _waveController.StartWave(_currentWave - 1);
    }

    private void SetWeapons(bool isHarvest)
    {
        _damageWeapon.SetActive(isHarvest == false);
        _harvestWeapon.SetActive(isHarvest);
    }

    private void SetNight(bool isNight)
    {
        if (_nightLight != null)
            _nightLight.SetActive(isNight);
    }

    private void OnWaveCompleted()
    {
        SetNight(isNight: false);

        if (_currentWave >= MaxWaves)
        {
            _isLevelCompleted = true;
            LevelCompleted?.Invoke();

            return;
        }

        _resourceSpawner.SpawnRandom();
        StartDay();
    }

    private void NotifyTimer()
    {
        int seconds = Mathf.CeilToInt(_dayTimeLeft);

        if (seconds == _sentSeconds)
            return;

        _sentSeconds = seconds;
        DayTimerChanged?.Invoke(seconds);
    }
}
