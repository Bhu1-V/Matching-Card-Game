using UnityEngine;

/// <summary>
/// Manages the activation and deactivation of main UI screens.
/// </summary>
public class UIManager : MonoBehaviour {
    [Tooltip("The main GameObject for the level selection screen.")]
    [SerializeField] private GameObject _levelSelectPanel;

    [Tooltip("The main GameObject for the active gameplay screen (the grid's parent).")]
    [SerializeField] private GameObject _gameplayPanel;

    void Awake() {
        Services.Register(this);
    }

    /// <summary>
    /// Called by GameManager to synchronize UI state.
    /// </summary>
    public void ShowPanel(GameManager.GameState state) {
        // Show Level Select for BOOT and LEVEL_SELECT states
        _levelSelectPanel.SetActive(state == GameManager.GameState.BOOT || state == GameManager.GameState.LEVEL_SELECT);

        // Show Gameplay for GAMEPLAY_START, GAMEPLAY, and LEVEL_COMPLETE (until the dialog pops up)
        _gameplayPanel.SetActive(
            state == GameManager.GameState.GAMEPLAY_START ||
            state == GameManager.GameState.GAMEPLAY ||
            state == GameManager.GameState.LEVEL_COMPLETE
        );
    }
}