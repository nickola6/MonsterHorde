using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseView : MonoBehaviour
{
    [SerializeField] private Button _pauseButton;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _homeButton;
    [SerializeField] private GameObject _pauseScreen;
    [SerializeField] private SettingsView _settingsScreen;
    [SerializeField] private PauseService _pauseService;
    [SerializeField] private int _mainMenuSceneIndex;

    private void OnEnable()
    {
        _pauseButton.onClick.AddListener(OnPauseClicked);
        _resumeButton.onClick.AddListener(OnResumeClicked);
        _settingsButton.onClick.AddListener(OnSettingsClicked);
        _homeButton.onClick.AddListener(ReturnToMenu);
        _settingsScreen.HomeButton.onClick.AddListener(ReturnToMenu);
        _settingsScreen.ResumeButton.onClick.AddListener(OnSettingsResumeClicked);
        _pauseService.PausedChanged += OnPausedChanged;

        _pauseScreen.SetActive(_pauseService.IsPaused);
    }

    private void OnDisable()
    {
        _pauseButton.onClick.RemoveListener(OnPauseClicked);
        _resumeButton.onClick.RemoveListener(OnResumeClicked);
        _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        _homeButton.onClick.RemoveListener(ReturnToMenu);
        _settingsScreen.HomeButton.onClick.RemoveListener(ReturnToMenu);
        _settingsScreen.ResumeButton.onClick.RemoveListener(OnSettingsResumeClicked);
        _pauseService.PausedChanged -= OnPausedChanged;
    }

    private void OnPauseClicked()
    {
        _pauseService.Pause();
    }

    private void OnResumeClicked()
    {
        _pauseService.Resume();
    }

    private void OnSettingsClicked()
    {
        _settingsScreen.Open(SettingsOpenContext.FromPause);
    }

    private void OnSettingsResumeClicked()
    {
        _settingsScreen.Close();
    }

    private void ReturnToMenu()
    {
        _pauseService.Resume();
        SceneManager.LoadScene(_mainMenuSceneIndex);
    }

    private void OnPausedChanged(bool isPaused)
    {
        _pauseScreen.SetActive(isPaused);
    }
}
