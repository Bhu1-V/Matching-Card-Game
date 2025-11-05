using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(RectTransform))]
public class DynamicGridScaler : MonoBehaviour {

    [Header("Grid Settings")]
    [Tooltip("The fixed pixel spacing between each cell.")]
    [SerializeField] private float _fixedSpacing = 10f;

    private GridLayoutGroup _gridLayoutGroup;
    private RectTransform _rectTransform;

    private int _columns;
    private int _rows;
    private float _cardAspectRatio = 1f;

    void Awake() {
        _gridLayoutGroup = GetComponent<GridLayoutGroup>();
        _rectTransform = GetComponent<RectTransform>();

        _gridLayoutGroup.padding.left = 0;
        _gridLayoutGroup.padding.right = 0;
        _gridLayoutGroup.padding.top = 0;
        _gridLayoutGroup.padding.bottom = 0;
    }

    public void UpdateGridDimensions(int columns, int rows, float cardAspectRatio){
        _columns = columns;
        _rows = rows;
        _cardAspectRatio = (cardAspectRatio <= 0) ? 1f : cardAspectRatio;

        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayoutGroup.constraintCount = columns;

        CalculateLayout();
    }

    private void OnRectTransformDimensionsChange() {
        if (_columns > 0 && _rows > 0) {
            CalculateLayout();
        }
    }

    private void CalculateLayout() {
        if (_rectTransform == null || _columns == 0 || _rows == 0) return;

        // --- 1. Apply Fixed Spacing ---
        _gridLayoutGroup.spacing = new Vector2(_fixedSpacing, _fixedSpacing);

        // --- 2. Calculate Usable Area ---
        // This is the total size of the container
        float usableWidth = _rectTransform.rect.width;
        float usableHeight = _rectTransform.rect.height;

        // --- 3. Calculate Cell Size based on Aspect Ratio & Fixed Spacing ---
        
        // We are solving for 'cellWidth' (w).
        // h = cellHeight = w / aspect
        // s = spacing = _fixedSpacing

        // Equation for Width:
        // usableWidth = (cols * w) + (cols - 1) * s
        // (usableWidth - (cols - 1) * s) = (cols * w)
        // w = (usableWidth - (cols - 1) * s) / cols
        float totalSpacingWidth = (_columns - 1) * _fixedSpacing;
        float cellWidth_fromWidth = (usableWidth - totalSpacingWidth) / _columns;

        // Equation for Height:
        // usableHeight = (rows * h) + (rows - 1) * s
        // usableHeight = (rows * (w / aspect)) + (rows - 1) * s
        // (usableHeight - (rows - 1) * s) = rows * w / aspect
        // w = (usableHeight - (rows - 1) * s) * aspect / rows
        float totalSpacingHeight = (_rows - 1) * _fixedSpacing;
        float cellHeight_fromHeight = (usableHeight - totalSpacingHeight) / _rows;
        
        // Convert the height-constrained value back to a width to compare
        float cellWidth_fromHeight = cellHeight_fromHeight * _cardAspectRatio;

        // Use the smaller of the two calculated widths to fit *both* constraints
        float finalCellWidth = Mathf.Floor(Mathf.Min(cellWidth_fromWidth, cellWidth_fromHeight));

        // Handle cases where spacing is too large for the container
        if (finalCellWidth <= 0) finalCellWidth = 1f;

        float finalCellHeight = Mathf.Floor(finalCellWidth / _cardAspectRatio);

        // --- 4. Apply Final Cell Size ---
        _gridLayoutGroup.cellSize = new Vector2(finalCellWidth, finalCellHeight);
    }
}