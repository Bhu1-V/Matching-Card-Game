using System;
using System.Collections.Generic;

/// <summary>
/// Serializable class for storing persistent game data.
/// </summary>
[Serializable]
public class HighScoreEntry {
    public string levelID;
    public int score;
}

[Serializable]
public class SaveData {
    public int unlockedLevelIndex = 0;

    public List<HighScoreEntry> highScores = new List<HighScoreEntry>();
}