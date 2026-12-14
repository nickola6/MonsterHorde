using System;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    private const string MusicKey = "Settings.MusicOn";
    private const string SoundsKey = "Settings.SoundsOn";
    private const string DamageNumbersKey = "Settings.DamageNumbersOn";
    private const string FloatingJoystickKey = "Settings.FloatingJoystick";

    private const int EnabledValue = 1;
    private const int DisabledValue = 0;

    [SerializeField] private bool _musicOn;
    [SerializeField] private bool _soundsOn;
    [SerializeField] private bool _damageNumbersOn;
    [SerializeField] private bool _floatingJoystick;

    public event Action<bool> MusicChanged;
    public event Action<bool> SoundsChanged;
    public event Action<bool> DamageNumbersChanged;
    public event Action<bool> FloatingJoystickChanged;

    public bool MusicOn => _musicOn;
    public bool SoundsOn => _soundsOn;
    public bool DamageNumbersOn => _damageNumbersOn;
    public bool FloatingJoystick => _floatingJoystick;

    private void Awake()
    {
        _musicOn = ReadFlag(MusicKey);
        _soundsOn = ReadFlag(SoundsKey);
        _damageNumbersOn = ReadFlag(DamageNumbersKey);
        _floatingJoystick = ReadFlag(FloatingJoystickKey);
    }

    public void SetMusic(bool value)
    {
        if (_musicOn == value)
            return;

        _musicOn = value;
        SaveFlag(MusicKey, value);

        MusicChanged?.Invoke(value);
    }

    public void SetSounds(bool value)
    {
        if (_soundsOn == value)
            return;

        _soundsOn = value;
        SaveFlag(SoundsKey, value);

        SoundsChanged?.Invoke(value);
    }

    public void SetDamageNumbers(bool value)
    {
        if (_damageNumbersOn == value)
            return;

        _damageNumbersOn = value;
        SaveFlag(DamageNumbersKey, value);

        DamageNumbersChanged?.Invoke(value);
    }

    public void SetFloatingJoystick(bool value)
    {
        if (_floatingJoystick == value)
            return;

        _floatingJoystick = value;
        SaveFlag(FloatingJoystickKey, value);

        FloatingJoystickChanged?.Invoke(value);
    }

    private bool ReadFlag(string key)
    {
        int saved = PlayerPrefs.GetInt(key, EnabledValue);
        return saved == EnabledValue;
    }

    private void SaveFlag(string key, bool value)
    {
        int saved = value ? EnabledValue : DisabledValue;
        PlayerPrefs.SetInt(key, saved);
        PlayerPrefs.Save();
    }
}
