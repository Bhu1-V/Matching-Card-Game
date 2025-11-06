using UnityEngine;
using System;

/// <summary>
/// Manages the player's current score, combos, and penalties.
/// </summary>
public class ScoreManager : MonoBehaviour {

    [Header("Scoring Rules")]
    [Tooltip("The base score awarded for a single match (multiplied by combo).")]
    [SerializeField] private int _baseScorePerMatch = 100;
    [Tooltip("The score subtracted for a mismatch.")]
    [SerializeField] private int _mismatchPenalty = 25;
    [Tooltip("The maximum combo multiplier. Set to 0 for no limit.")]
    [SerializeField] private int _maxComboMultiplier = 5;

    public int CurrentScore { get; private set; }
    public int CurrentCombo { get; private set; }

    // Event for UI to subscribe to
    public event Action<int> OnScoreChanged;
    public event Action<int> OnComboChanged;
    public event Action OnScoreReset;

    void Awake() {
        Services.Register(this);
    }

    public void ResetScore() {
        CurrentScore = 0;
        OnScoreReset?.Invoke();
        OnScoreChanged?.Invoke(CurrentScore);

        CurrentCombo = 0;
        OnComboChanged?.Invoke(CurrentCombo);
    }

    public void RegisterMatch() {
        // Increment combo
        CurrentCombo++;
        if(_maxComboMultiplier > 0) {
            CurrentCombo = Mathf.Min(CurrentCombo, _maxComboMultiplier);
        }

        // Calculate and add score
        int scoreToAdd = _baseScorePerMatch * CurrentCombo;

        CurrentScore += scoreToAdd;

        // Fire events for UI
        OnScoreChanged?.Invoke(CurrentScore);
        OnComboChanged?.Invoke(CurrentCombo);
    }

    public void RegisterMismatch() {
        // Reset combo if one was active
        if(CurrentCombo > 0) {
            CurrentCombo = 0;
            OnComboChanged?.Invoke(CurrentCombo);
        }

        ApplyPenalty(_mismatchPenalty);
    }

    public void ApplyPenalty(int penaltyAmount) {
        // Apply penalty, ensuring score doesn't go below zero
        CurrentScore -= penaltyAmount;
        if(CurrentScore < 0) {
            CurrentScore = 0;
        }

        OnScoreChanged?.Invoke(CurrentScore);
    }
}