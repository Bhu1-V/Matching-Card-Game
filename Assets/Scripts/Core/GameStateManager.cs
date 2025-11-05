using UnityEngine;

/// <summary>
/// Manages the game's flow with FSM.
/// </summary>
public class GameStateManager : MonoBehaviour {
    void Awake() {
        Services.Register(this);
    }
}