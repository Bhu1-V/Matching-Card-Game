using UnityEngine;
using System;

/// <summary>
/// Manages the player's current score and score events.
/// </summary>
public class ScoreManager : MonoBehaviour {

    public int CurrentScore { get; private set; }

    // Event for UI to subscribe to
    public event Action<int> OnScoreChanged;

    void Awake() {
        Services.Register(this);
    }

    public void ResetScore() {
        CurrentScore = 0;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void AddScore(int amount) {
        if(amount <= 0) return;

        CurrentScore += amount;
        OnScoreChanged?.Invoke(CurrentScore);
    }
}