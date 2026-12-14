using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuView : MonoBehaviour
{
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _improvementsButton;
    [SerializeField] private Button _leftArrowButton;
    [SerializeField] private Button _rightArrowButton;
    [SerializeField] private TextMeshProUGUI _levelNumberText;
    [SerializeField] private TextMeshProUGUI _coinsText;
    [SerializeField] private SettingsView _settingsScreen;
    [SerializeField] private GameObject _upgradesScreen;
    [SerializeField] private AttentionBadge _attentionBadge;
    [SerializeField] private GameProgress _gameProgress;
    [SerializeField] private CoinWallet _coinWallet;
    [SerializeField] private int _levelSceneIndex;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(OnStartClicked);
        _settingsButton.onClick.AddListener(OnSettingsClicked);
        _improvementsButton.onClick.AddListener(OnImprovementsClicked);
        _leftArrowButton.onClick.AddListener(OnLeftArrowClicked);
        _rightArrowButton.onClick.AddListener(OnRightArrowClicked);
        _settingsScreen.CloseButton.onClick.AddListener(OnSettingsCloseClicked);
        _gameProgress.LevelChanged += OnLevelChanged;
        _coinWallet.CoinsChanged += OnCoinsChanged;

        _attentionBadge.SetVisible(true);
        ShowLevel(_gameProgress.LevelIndex);
        ShowCoins(_coinWallet.Coins);
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(OnStartClicked);
        _settingsButton.onClick.RemoveListener(OnSettingsClicked);
        _improvementsButton.onClick.RemoveListener(OnImprovementsClicked);
        _leftArrowButton.onClick.RemoveListener(OnLeftArrowClicked);
        _rightArrowButton.onClick.RemoveListener(OnRightArrowClicked);
        _settingsScreen.CloseButton.onClick.RemoveListener(OnSettingsCloseClicked);
        _gameProgress.LevelChanged -= OnLevelChanged;
        _coinWallet.CoinsChanged -= OnCoinsChanged;
    }

    private void ShowLevel(int index)
    {
        _levelNumberText.text = (index + 1).ToString();
    }

    private void ShowCoins(int coins)
    {
        _coinsText.text = coins.ToString();
    }

    private void OnStartClicked()
    {
        SceneManager.LoadScene(_levelSceneIndex);
    }

    private void OnSettingsClicked()
    {
        _settingsScreen.Open(SettingsOpenContext.FromMenu);
    }

    private void OnSettingsCloseClicked()
    {
        _settingsScreen.Close();
    }

    private void OnImprovementsClicked()
    {
        _upgradesScreen.SetActive(true);
    }

    private void OnLeftArrowClicked()
    {
        _gameProgress.Previous();
    }

    private void OnRightArrowClicked()
    {
        _gameProgress.Next();
    }

    private void OnLevelChanged(int index)
    {
        ShowLevel(index);
    }

    private void OnCoinsChanged(int coins)
    {
        ShowCoins(coins);
    }
}
