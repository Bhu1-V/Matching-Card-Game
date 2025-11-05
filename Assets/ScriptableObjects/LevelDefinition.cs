using System;
using UnityEngine;

/// <summary>
/// Defintion of level and its column and row requirements.
/// </summary>
[Serializable]
public class LevelDefinition {
    [Tooltip("The name of the level")]
    public string LevelName;

    private const int MIN_SIZE = 1;
    private const int MAX_SIZE = 10;

    [Tooltip("Number of columns in the grid.")]
    [Range(MIN_SIZE, MAX_SIZE)]
    public int Columns = 4;

    [Tooltip("Number of rows in the grid.")]
    [Range(MIN_SIZE, MAX_SIZE)]
    public int Rows = 4;

    [Tooltip("Time at the start of level for player to memorize cards.")]
    public float MemorizeTime = 2.0f;

    [Header("Grid Status")]
    [Tooltip("Total elements in the grid. MUST be an even number.")]
    public int TotalElements;

    [Tooltip("Is the current configuration valid?")]
    public bool IsValid;

    public void Validate() {
        // Invalid state: ODD * ODD = ODD
        if(Rows % 2 != 0 && Columns % 2 != 0) {
            // Both are odd. We must fix it by nudging the columns value.
            if(Columns < MAX_SIZE) {
                Columns++;
            } else {
                // We're at the max (e.g., 9x9), so we must subtract 1
                Columns--;
            }
        }

        // Update the status fields so the designer can see the result
        TotalElements = Rows * Columns;
        IsValid = (TotalElements % 2 == 0);
    }
}