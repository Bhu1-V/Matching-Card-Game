using UnityEngine;

/// <summary>
/// The main entry point and orchestrator of the game's flow.
/// </summary>
public class GameManager : MonoBehaviour {

    [Tooltip("The ScriptableObject containing all level definitions")]
    [SerializeField] private LevelDatabaseSO _levelDatabase;

    public enum GameState {
        BOOT,
        LEVEL_SELECT,
        GAMEPLAY_START,
        GAMEPLAY,
        LEVEL_COMPLETE
    }

    private GameState _currentState;
    private int _currentLevelIndex;
    private GridManager _gridManager;

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _gridManager = Services.Get<GridManager>();
        ChangeState(GameState.BOOT);
    }

    public void ChangeState(GameState newState) {
        // OnExit logic
        switch(_currentState) {
        }

        _currentState = newState;
        Debug.Log($"Game State Changed to: {_currentState}");

        // OnEnter logic
        switch(newState) {
            case GameState.BOOT:
                ChangeState(GameState.LEVEL_SELECT);
                break;

            case GameState.LEVEL_SELECT:
                _gridManager.ClearGrid(); // Clear grid if returning to menu
                break;

            case GameState.GAMEPLAY_START:
                if(_levelDatabase.Levels.Count <= _currentLevelIndex) {
                    Debug.LogError($"GameManager: Invalid level index: {_currentLevelIndex}");
                    ChangeState(GameState.LEVEL_SELECT);
                    return;
                }

                LevelDefinition level = _levelDatabase.Levels[_currentLevelIndex];
                _gridManager.GenerateGrid(level.Columns, level.Rows);

                ChangeState(GameState.GAMEPLAY);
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