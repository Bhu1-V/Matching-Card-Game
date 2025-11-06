using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    [SerializeField] private GameObject _levelSelectPanel;
    [SerializeField] private GameObject _gameplayPanel;
    [SerializeField] private GameObject _gameOverPanel;

    [Header("Gameplay Components")]
    [SerializeField] private CircularTimer _memorizeTimer;
    [SerializeField] private Button _gameplayBackButton;
    [SerializeField] private Button _gameplayHelpButton; 

    private GameStateManager _gameStateManager;

    void Awake() {
        Services.Register(this);


        if(_gameplayBackButton != null) {
            _gameplayBackButton.onClick.AddListener(OnGameplayBackClicked);
        } else {
            Debug.LogWarning("UIManager: Gameplay Back Button is not assigned in the inspector.");
        }

        if(_gameplayHelpButton != null) {
            _gameplayHelpButton.onClick.AddListener(OnGameplayHelpClicked);
        } else {
            Debug.LogWarning("UIManager: Gameplay Help Button is not assigned in the inspector.");
        }
    }

    void Start() {
        // Cache the GameStateManager
        _gameStateManager = Services.Get<GameStateManager>();
    }

    private void OnGameplayBackClicked() {

        if(_gameStateManager != null) {
            _gameStateManager.StopGameplay();
        }

        GameManager gameManager = Services.Get<GameManager>();
        if(gameManager != null) {
            gameManager.ChangeState(GameManager.GameState.LEVEL_SELECT);
        }
    }

    private void OnGameplayHelpClicked() {
        if(_gameStateManager != null && !_gameStateManager.IsShowingHelp) {
            _gameStateManager.ShowHelp();
            StartCoroutine(ManageButtonCooldown());
        }
    }

    private IEnumerator ManageButtonCooldown() {
        if(_gameplayHelpButton != null) _gameplayHelpButton.interactable = false;
        if(_gameplayBackButton != null) _gameplayBackButton.interactable = false;

        if(_gameStateManager != null) {
            yield return new WaitUntil(() => _gameStateManager.IsShowingHelp == true);
            yield return new WaitUntil(() => _gameStateManager.IsShowingHelp == false);
        } else {
            yield return new WaitForSeconds(2.6f);
        }

        if(_gameplayHelpButton != null) _gameplayHelpButton.interactable = true;
        if(_gameplayBackButton != null) _gameplayBackButton.interactable = true;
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

        if(_gameplayHelpButton != null) {
            _gameplayHelpButton.gameObject.SetActive(state == GameManager.GameState.GAMEPLAY);
        }

        if(_memorizeTimer != null) {
            bool showTimer = (state == GameManager.GameState.MEMORIZE_START);
            _memorizeTimer.gameObject.SetActive(showTimer);

            if(!showTimer) {
                _memorizeTimer.StopTimer();
            }
        }
    }
}