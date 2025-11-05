using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour {

    [SerializeField] private LevelDatabaseSO _levelDatabase;

    public enum GameState {
        BOOT,
        LEVEL_SELECT,
        GAMEPLAY_START,
        MEMORIZE_START,
        GAMEPLAY,
        LEVEL_COMPLETE
    }

    private GameState _currentState;
    private int _currentLevelIndex;
    private GridManager _gridManager;
    private GameStateManager _gameStateManager;
    private UIManager _uiManager;

    public LevelDefinition CurrentLevel { get; private set; }

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _gridManager = Services.Get<GridManager>();
        _gameStateManager = Services.Get<GameStateManager>();
        _uiManager = Services.Get<UIManager>();
        ChangeState(GameState.BOOT);
    }

    public void ChangeState(GameState newState) {
        // OnExit logic
        switch(_currentState) {
        }

        _currentState = newState;
        Debug.Log($"Game State Changed to: {_currentState}");

        _uiManager.ShowPanel(newState);

        // OnEnter logic
        switch(newState) {
            case GameState.BOOT:
                ChangeState(GameState.LEVEL_SELECT);
                break;

            case GameState.LEVEL_SELECT:
                _gridManager.ClearGrid();
                break;

            case GameState.GAMEPLAY_START:
                if(_levelDatabase.Levels.Count <= _currentLevelIndex) {
                    Debug.LogError($"GameManager: Invalid level index: {_currentLevelIndex}");
                    ChangeState(GameState.LEVEL_SELECT);
                    return;
                }

                CurrentLevel = _levelDatabase.Levels[_currentLevelIndex];
                List<Card> cards = _gridManager.GenerateGrid(CurrentLevel.Columns, CurrentLevel.Rows);
                _gameStateManager.StartGameplay(CurrentLevel.TotalElements / 2, cards);

                ChangeState(GameState.MEMORIZE_START);
                break;

            case GameState.MEMORIZE_START:
                _gameStateManager.StartMemorizePhase(CurrentLevel.MemorizeTime);
                break;

            case GameState.GAMEPLAY:
                break;

            case GameState.LEVEL_COMPLETE:
                break;
        }
    }

    public void StartLevel(int levelIndex) {
        _currentLevelIndex = levelIndex;
        ChangeState(GameState.GAMEPLAY_START);
    }
}