using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Manages the Game Over / Level Complete dialog panel.
/// </summary>
public class GameOverDialog : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI _yourScoreText;
    [SerializeField] private TextMeshProUGUI _highScoreText;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _nextLevelButton;
    [SerializeField] private Button _levelSelectButton;

    private int _currentLevelIndex;
    private GameManager _gameManager;

    void Awake() {
        _restartButton.onClick.AddListener(OnRestart);
        _nextLevelButton.onClick.AddListener(OnNextLevel);
        _levelSelectButton.onClick.AddListener(OnLevelSelect);
    }

    void Start() {
        _gameManager = Services.Get<GameManager>();
    }

    /// <summary>
    /// Populates the dialog with the player's results.
    /// </summary>
    public void Populate(int yourScore, int highScore, int currentLevelIndex, bool hasNextLevel) {
        _currentLevelIndex = currentLevelIndex;
        _yourScoreText.SetText($"Your Score: {yourScore}");
        _highScoreText.SetText($"High Score: {highScore}");
        _nextLevelButton.interactable = hasNextLevel;
    }

    private void OnRestart() {
        _gameManager.StartLevel(_currentLevelIndex);
    }

    private void OnNextLevel() {
        _gameManager.StartLevel(_currentLevelIndex + 1);
    }

    private void OnLevelSelect() {
        _gameManager.ChangeState(GameManager.GameState.LEVEL_SELECT);
    }
}