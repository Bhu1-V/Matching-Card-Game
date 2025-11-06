using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(RectTransform))]
public class DynamicGridScaler : MonoBehaviour {

    [Header("Grid Settings")]
    [Tooltip("The spacing between cells, as a percentage of cell size (e.g., 0.1 for 10%).")]
    [SerializeField][Range(0f, 1f)] private float _spacingPercent = 0.1f;
    [Tooltip("Fixed padding at the top of the grid.")]
    [SerializeField] private float _paddingTop = 10f;
    [Tooltip("Fixed padding at the bottom of the grid.")]
    [SerializeField] private float _paddingBottom = 10f;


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
        _gridLayoutGroup.padding.top = (int)_paddingTop;
        _gridLayoutGroup.padding.bottom = (int)_paddingBottom;
    }

    public void UpdateGridDimensions(int columns, int rows, float cardAspectRatio) {
        _columns = columns;
        _rows = rows;
        _cardAspectRatio = (cardAspectRatio <= 0) ? 1f : cardAspectRatio;

        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayoutGroup.constraintCount = columns;

        CalculateLayout();
    }

    private void OnRectTransformDimensionsChange() {
        if(_columns > 0 && _rows > 0) {
            CalculateAndApplyLayout();
        }
    }

    public void CalculateAndApplyLayout() {
        var (cellSize, spacing) = CalculateLayoutInternal();

        _gridLayoutGroup.cellSize = cellSize;
        _gridLayoutGroup.spacing = spacing;
    }

    public (Vector2 cellSize, Vector2 spacing) GetCalculatedLayout() {
        return CalculateLayoutInternal();
    }

    private (Vector2 cellSize, Vector2 spacing) CalculateLayoutInternal() {
        if(_rectTransform == null || _columns == 0 || _rows == 0) {
            return (Vector2.zero, Vector2.zero);
        }

        // --- 1. Apply Padding ---
        _gridLayoutGroup.padding.top = (int)_paddingTop;
        _gridLayoutGroup.padding.bottom = (int)_paddingBottom;
        _gridLayoutGroup.padding.left = 0;
        _gridLayoutGroup.padding.right = 0;

        // --- 2. Calculate Usable Area ---
        float usableWidth = _rectTransform.rect.width;
        float usableHeight = _rectTransform.rect.height - _paddingTop - _paddingBottom;

        // --- 3. Calculate Cell Size based on Percentage Spacing ---

        // We are solving for 'cellWidth' (w).
        // s_w = w * spacingPercent (horizontal spacing)
        // h = w / aspect (cell height)
        // s_h = h * spacingPercent (vertical spacing)

        // Equation for Width:
        // usableWidth = (cols * w) + (cols - 1) * s_w
        // usableWidth = (cols * w) + (cols - 1) * (w * spacingPercent)
        // usableWidth = w * (cols + (cols - 1) * spacingPercent)
        // w = usableWidth / (cols + (cols - 1) * spacingPercent)
        float totalWidthUnits = _columns + ((_columns - 1) * _spacingPercent);
        float cellWidth_fromWidth = (totalWidthUnits > 0) ? usableWidth / totalWidthUnits : 0;

        // Equation for Height:
        // usableHeight = (rows * h) + (rows - 1) * s_h
        // usableHeight = (rows * h) + (rows - 1) * (h * spacingPercent)
        // usableHeight = h * (rows + (rows - 1) * spacingPercent)
        // h = usableHeight / (rows + (rows - 1) * spacingPercent)
        float totalHeightUnits = _rows + ((_rows - 1) * _spacingPercent);
        float cellHeight_fromHeight = (totalHeightUnits > 0) ? usableHeight / totalHeightUnits : 0;

        // Convert the height-constrained value back to a width to compare
        // w = h * aspect
        float cellWidth_fromHeight = cellHeight_fromHeight * _cardAspectRatio;

        // Use the smaller of the two calculated widths to fit *both* constraints
        float finalCellWidth = Mathf.Floor(Mathf.Min(cellWidth_fromWidth, cellWidth_fromHeight));

        // Handle cases where spacing/padding is too large for the container
        if(finalCellWidth <= 0) finalCellWidth = 1f;

        float finalCellHeight = Mathf.Floor(finalCellWidth / _cardAspectRatio);

        // --- 4. Calculate Final Spacing based on final cell size ---
        float finalSpacingX = Mathf.Floor(finalCellWidth * _spacingPercent);
        float finalSpacingY = Mathf.Floor(finalCellHeight * _spacingPercent);

        // --- 5. Return Final Cell Size & Spacing ---
        return (new Vector2(finalCellWidth, finalCellHeight), new Vector2(finalSpacingX, finalSpacingY));
    }

    private void CalculateLayout() {
        CalculateAndApplyLayout();
    }
}