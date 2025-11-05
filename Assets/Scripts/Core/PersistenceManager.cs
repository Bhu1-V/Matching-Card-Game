using UnityEngine;
using System.IO;
using System;
using System.Linq;

/// <summary>
/// Manages saving and loading game data.
/// </summary>
public class PersistenceManager : MonoBehaviour {

    private SaveData _saveData = new SaveData();
    private string _savePath;

    public int GetUnlockedLevelIndex() => _saveData.unlockedLevelIndex;

    void Awake() {
        Services.Register(this);
        _savePath = Path.Combine(Application.persistentDataPath, "gamedata.json");
        LoadGame();
    }

    // Loads the game from disk 
    public void LoadGame() {
        if(!File.Exists(_savePath)) {
            _saveData = new SaveData(); // Create new data if no file
            SaveGame();
            return;
        }

        try {
            string json = File.ReadAllText(_savePath);
            SaveData loadedData = JsonUtility.FromJson<SaveData>(json);

            if(loadedData != null) {
                _saveData = loadedData;
            } else {
                Debug.LogWarning("Failed to load save data. File was corrupt. Creating new file.");
                _saveData = new SaveData();
            }
        } catch(Exception e) {
            Debug.LogError($"Error loading save file: {e.Message}. Creating new save data.");
            _saveData = new SaveData();
        }
    }

    public void SaveGame() {
        try {
            string json = JsonUtility.ToJson(_saveData, true);
            File.WriteAllText(_savePath, json);
        } catch(Exception e) {
            Debug.LogError($"Error saving game data: {e.Message}");
        }
    }

    public int GetHighScore(string levelID) {
        HighScoreEntry entry = _saveData.highScores.FirstOrDefault(e => e.levelID == levelID);
        return entry != null ? entry.score : 0;
    }

    public bool UpdateHighScore(string levelID, int newScore) {
        HighScoreEntry entry = _saveData.highScores.FirstOrDefault(e => e.levelID == levelID);

        if(entry != null) {
            // Entry exists, check if new score is higher
            if(newScore > entry.score) {
                entry.score = newScore;
                SaveGame();
                return true; // New high score
            }
        } else {
            // No entry found, this is the first high score for this level
            _saveData.highScores.Add(new HighScoreEntry { levelID = levelID, score = newScore });
            SaveGame();
            return true; // New high score
        }
        return false; // Did not beat high score
    }

    public void UnlockNextLevel(int levelIndex) {
        if(levelIndex > _saveData.unlockedLevelIndex) {
            _saveData.unlockedLevelIndex = levelIndex;
            SaveGame();
        }
    }
}