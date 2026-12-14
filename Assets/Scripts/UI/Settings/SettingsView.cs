using UnityEngine;
using UnityEngine.UI;

public class SettingsView : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _homeButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _languageButton;
    [SerializeField] private Toggle _musicToggle;
    [SerializeField] private Toggle _soundsToggle;
    [SerializeField] private Toggle _damageNumbersToggle;
    [SerializeField] private Toggle _joystickToggle;
    [SerializeField] private GameSettings _settings;

    public Button CloseButton => _closeButton;
    public Button HomeButton => _homeButton;
    public Button ResumeButton => _resumeButton;

    private void Awake()
    {
        _musicToggle.onValueChanged.AddListener(OnMusicToggled);
        _soundsToggle.onValueChanged.AddListener(OnSoundsToggled);
        _damageNumbersToggle.onValueChanged.AddListener(OnDamageNumbersToggled);
        _joystickToggle.onValueChanged.AddListener(OnJoystickToggled);
        _settings.MusicChanged += ShowMusic;
        _settings.SoundsChanged += ShowSounds;
        _settings.DamageNumbersChanged += ShowDamageNumbers;
        _settings.FloatingJoystickChanged += ShowJoystick;

        SyncToggles();
    }

    private void OnDestroy()
    {
        _musicToggle.onValueChanged.RemoveListener(OnMusicToggled);
        _soundsToggle.onValueChanged.RemoveListener(OnSoundsToggled);
        _damageNumbersToggle.onValueChanged.RemoveListener(OnDamageNumbersToggled);
        _joystickToggle.onValueChanged.RemoveListener(OnJoystickToggled);
        _settings.MusicChanged -= ShowMusic;
        _settings.SoundsChanged -= ShowSounds;
        _settings.DamageNumbersChanged -= ShowDamageNumbers;
        _settings.FloatingJoystickChanged -= ShowJoystick;
    }

    public void Open(SettingsOpenContext context)
    {
        bool openedFromPause = context == SettingsOpenContext.FromPause;

        _languageButton.interactable = false;
        _closeButton.gameObject.SetActive(openedFromPause == false);
        _homeButton.gameObject.SetActive(openedFromPause);
        _resumeButton.gameObject.SetActive(openedFromPause);

        gameObject.SetActive(true);
        SyncToggles();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    private void SyncToggles()
    {
        _musicToggle.SetIsOnWithoutNotify(_settings.MusicOn);
        _soundsToggle.SetIsOnWithoutNotify(_settings.SoundsOn);
        _damageNumbersToggle.SetIsOnWithoutNotify(_settings.DamageNumbersOn);
        _joystickToggle.SetIsOnWithoutNotify(_settings.FloatingJoystick);
    }

    private void ShowMusic(bool value) => _musicToggle.SetIsOnWithoutNotify(value);

    private void ShowSounds(bool value) => _soundsToggle.SetIsOnWithoutNotify(value);

    private void ShowDamageNumbers(bool value) => _damageNumbersToggle.SetIsOnWithoutNotify(value);

    private void ShowJoystick(bool value) => _joystickToggle.SetIsOnWithoutNotify(value);

    private void OnMusicToggled(bool value)
    {
        _settings.SetMusic(value);
    }

    private void OnSoundsToggled(bool value)
    {
        _settings.SetSounds(value);
    }

    private void OnDamageNumbersToggled(bool value)
    {
        _settings.SetDamageNumbers(value);
    }

    private void OnJoystickToggled(bool value)
    {
        _settings.SetFloatingJoystick(value);
    }
}
