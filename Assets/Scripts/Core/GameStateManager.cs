using UnityEngine;

/// <summary>
/// Manages the game's flow with FSM.
/// </summary>
public class GameStateManager : MonoBehaviour {
    void Awake() {
        // Register this manager with the ServiceLocator
        Services.Register(this);
    }
}