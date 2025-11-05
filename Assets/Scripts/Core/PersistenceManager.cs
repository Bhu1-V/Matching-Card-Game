using UnityEngine;

/// <summary>
/// Manages saving and loading game data.
/// </summary>
public class PersistenceManager : MonoBehaviour {
    private SaveData _saveData = new SaveData();

    public int GetUnlockedLevelIndex() => _saveData.unlockedLevelIndex;

    void Awake() {
        Services.Register(this);
    }
}