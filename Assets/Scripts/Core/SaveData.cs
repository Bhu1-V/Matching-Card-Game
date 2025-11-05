using System;
using System.Collections.Generic;

/// <summary>
/// Serializable class for storing persistent game data.
/// </summary>
[Serializable]
public class SaveData {
    public int unlockedLevelIndex = 0;
    public Dictionary<string, int> highScores = new Dictionary<string, int>();
}