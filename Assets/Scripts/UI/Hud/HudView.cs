using TMPro;
using UnityEngine;

public class HudView : MonoBehaviour
{
    private const int SecondsInMinute = 60;

    [SerializeField] private TextMeshProUGUI _waveCurrent;
    [SerializeField] private TextMeshProUGUI _waveMax;
    [SerializeField] private TextMeshProUGUI _timerValue;
    [SerializeField] private GameObject _timerRoot;
    [SerializeField] private TextMeshProUGUI _woodValue;
    [SerializeField] private TextMeshProUGUI _coinValue;
    [SerializeField] private DayNightCycle _dayNightCycle;

    private void OnEnable()
    {
        _dayNightCycle.WaveChanged += OnWaveChanged;
        _dayNightCycle.DayTimerChanged += OnDayTimerChanged;
        _dayNightCycle.PhaseChanged += OnPhaseChanged;

        ShowWave(_dayNightCycle.CurrentWave, _dayNightCycle.MaxWaves);
        ShowTimer(_dayNightCycle.DayTimeLeft);
        OnPhaseChanged(_dayNightCycle.Phase);
    }

    private void OnDisable()
    {
        _dayNightCycle.WaveChanged -= OnWaveChanged;
        _dayNightCycle.DayTimerChanged -= OnDayTimerChanged;
        _dayNightCycle.PhaseChanged -= OnPhaseChanged;
    }

    public void ShowWave(int current, int max)
    {
        _waveCurrent.text = current.ToString();
        _waveMax.text = max.ToString();
    }

    public void ShowTimer(float seconds)
    {
        int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
        int minutes = totalSeconds / SecondsInMinute;
        int restSeconds = totalSeconds % SecondsInMinute;

        _timerValue.text = string.Format("{0:00}:{1:00}", minutes, restSeconds);
    }

    public void ShowTimerVisible(bool isVisible)
    {
        if (_timerRoot != null)
            _timerRoot.SetActive(isVisible);
    }

    public void ShowWood(int value)
    {
        _woodValue.text = value.ToString();
    }

    public void ShowCoins(int value)
    {
        _coinValue.text = value.ToString();
    }

    private void OnWaveChanged(int current, int max)
    {
        ShowWave(current, max);
    }

    private void OnDayTimerChanged(float seconds)
    {
        ShowTimer(seconds);
    }

    private void OnPhaseChanged(DayNightPhase phase)
    {
        ShowTimerVisible(phase == DayNightPhase.Day);
    }
}
