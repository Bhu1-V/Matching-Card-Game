using UnityEngine;

/// <summary>
/// The main entry point and orchestrator of the game's flow.
/// </summary>
public class GameManager : MonoBehaviour {
    public enum GameState {
        BOOT,
        LEVEL_SELECT,
        GAMEPLAY_START,
        GAMEPLAY,
        LEVEL_COMPLETE
    }

    private GameState _currentState;

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        ChangeState(GameState.BOOT);
    }

    public void ChangeState(GameState newState) {
        _currentState = newState;
        Debug.Log($"Game State Changed to: {_currentState}");
    }

    public void StartLevel(int levelIndex) {
        Debug.Log($"Attempting to start level: {levelIndex}");
        ChangeState(GameState.GAMEPLAY_START);
    }
}