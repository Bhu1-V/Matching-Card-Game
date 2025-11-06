using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    [SerializeField] private GameObject _levelSelectPanel;
    [SerializeField] private GameObject _gameplayPanel;
    [SerializeField] private GameObject _gameOverPanel;

    [Header("Gameplay Components")]
    [SerializeField] private CircularTimer _memorizeTimer;
    [SerializeField] private Button _gameplayBackButton;

    void Awake() {
        Services.Register(this);

        // Add listener for the new back button
        if(_gameplayBackButton != null) {
            _gameplayBackButton.onClick.AddListener(OnGameplayBackClicked);
        } else {
            Debug.LogWarning("UIManager: Gameplay Back Button is not assigned in the inspector.");
        }
    }

    private void OnGameplayBackClicked() {
        GameManager gameManager = Services.Get<GameManager>();
        if(gameManager != null) {
            gameManager.ChangeState(GameManager.GameState.LEVEL_SELECT);
        }
    }

    public CircularTimer GetMemorizeTimer() => _memorizeTimer;

    // Called by GameManager to synchronize UI state.
    public void ShowPanel(GameManager.GameState state) {
        // Show Level Select for BOOT and LEVEL_SELECT states
        _levelSelectPanel.SetActive(state == GameManager.GameState.BOOT || state == GameManager.GameState.LEVEL_SELECT);

        // Show Gameplay panel for all "in-game" states
        _gameplayPanel.SetActive(
            state == GameManager.GameState.GAMEPLAY_START ||
            state == GameManager.GameState.MEMORIZE_START ||
            state == GameManager.GameState.GAMEPLAY
        );

        // Show Game Over panel only on level complete
        _gameOverPanel.SetActive(state == GameManager.GameState.LEVEL_COMPLETE);

        if(_memorizeTimer != null) {
            bool showTimer = (state == GameManager.GameState.MEMORIZE_START);
            _memorizeTimer.gameObject.SetActive(showTimer);

            if(!showTimer) {
                _memorizeTimer.StopTimer();
            }
        }
    }
}