using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

/// <summary>
/// Central database for all available Level Definitions.
/// </summary>
[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Card-Match/Level Database")]
public class LevelDatabaseSO : ScriptableObject {
    [Tooltip("The list of all levels in the game, in order")]
    public List<LevelDefinition> Levels;

#if UNITY_EDITOR

    // Ensures all nested LevelDefinitions are validated and saves the asset.
    private void OnValidate() {
        if(Levels == null) return;

        // Iterate through all nested definitions and run their validation logic.
        foreach(LevelDefinition level in Levels) {
            if(level != null) {
                level.Validate();
            }
        }

        EditorUtility.SetDirty(this);
    }
#endif
}