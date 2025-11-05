using UnityEngine;

/// <summary>
/// Manages the player's current score and score events.
/// </summary>
public class ScoreManager : MonoBehaviour {
    void Awake() {
        Services.Register(this);
    }
}