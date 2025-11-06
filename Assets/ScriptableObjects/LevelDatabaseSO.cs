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

    private int _totalUniqueCardData = -1; // Cache for the count

    private int GetTotalUniqueCardCount() {
        if(_totalUniqueCardData == -1) {
            string[] guids = AssetDatabase.FindAssets("t:CardData");
            _totalUniqueCardData = guids.Length;
        }
        return _totalUniqueCardData;
    }

    // Ensures all nested LevelDefinitions are validated and saves the asset.
    private void OnValidate() {
        if(Levels == null) return;

        _totalUniqueCardData = -1;
        int totalUniqueCards = GetTotalUniqueCardCount();

        if(totalUniqueCards == 0) {
            Debug.LogWarning("LevelDatabaseSO: No 'CardData' assets found in project! All levels will likely be invalid.");
        }

        // Iterate through all nested definitions and run their validation logic.
        foreach(LevelDefinition level in Levels) {
            if(level != null) {
                level.Validate();

                if(level.IsValid) {
                    int requiredPairs = level.TotalElements / 2;

                    if(requiredPairs > totalUniqueCards) {
                        // This level is invalid because we don't have enough unique cards
                        level.IsValid = false;
                        level.ValidationMessage = $"INVALID: Requires {requiredPairs} unique cards, but only {totalUniqueCards} CardData assets exist in the project.";
                    } else {
                        // This level is valid
                        level.ValidationMessage = $"Valid: Requires {requiredPairs} pairs. ({totalUniqueCards} unique cards available)";
                    }
                }
            }
        }

        EditorUtility.SetDirty(this);
    }
#endif
}