using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dynamically calculates and sets the cell size of a GridLayoutGroup
/// to make it fit perfectly within its parent RectTransform.
/// </summary>
[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(RectTransform))]
public class DynamicGridScaler : MonoBehaviour {
    private GridLayoutGroup _gridLayoutGroup;
    private RectTransform _parentRectTransform;

    private int _columns;
    private int _rows;

    void Awake() {
        _gridLayoutGroup = GetComponent<GridLayoutGroup>();
        _parentRectTransform = transform.parent.GetComponent<RectTransform>();
    }

    /// <summary>
    /// Updates the grid dimensions and recalculates cell size.
    /// </summary>
    public void UpdateGridDimensions(int columns, int rows) {
        _columns = columns;
        _rows = rows;

        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayoutGroup.constraintCount = columns;

        CalculateCellSize();
    }

    // This is a built-in Unity callback
    private void OnRectTransformDimensionsChange() {
        if(_columns > 0 && _rows > 0) {
            CalculateCellSize();
        }
    }

    private void CalculateCellSize() {
        if(_parentRectTransform == null) return;

        float parentWidth = _parentRectTransform.rect.width;
        float parentHeight = _parentRectTransform.rect.height;

        float paddingH = _gridLayoutGroup.padding.left + _gridLayoutGroup.padding.right;
        float paddingV = _gridLayoutGroup.padding.top + _gridLayoutGroup.padding.bottom;

        float spacingH = _gridLayoutGroup.spacing.x * (_columns - 1);
        float spacingV = _gridLayoutGroup.spacing.y * (_rows - 1);

        float availableWidth = parentWidth - paddingH - spacingH;
        float availableHeight = parentHeight - paddingV - spacingV;

        float cellWidth = availableWidth / _columns;
        float cellHeight = availableHeight / _rows;

        float finalCellSize = Mathf.Min(cellWidth, cellHeight);

        _gridLayoutGroup.cellSize = new Vector2(finalCellSize, finalCellSize);
    }
}