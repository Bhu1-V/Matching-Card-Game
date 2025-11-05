using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
[RequireComponent(typeof(RectTransform))]
public class DynamicGridScaler : MonoBehaviour {

    [Header("Padding Override (Ratio of Parent Size)")]
    [Range(0f, 0.2f)]
    [SerializeField] private float _overallPaddingRatio = 0.05f;

    [Header("Spacing Override (Ratio of Cell Size)")]
    [Range(0f, 0.2f)]
    [SerializeField] private float _spacingRatio = 0.1f;

    private GridLayoutGroup _gridLayoutGroup;
    private RectTransform _rectTransform; // RectTransform of this component
    private RectTransform _parentRectTransform;

    private int _columns;
    private int _rows;
    private float _cardAspectRatio = 1f;

    void Awake() {
        _gridLayoutGroup = GetComponent<GridLayoutGroup>();
        _rectTransform = GetComponent<RectTransform>();

        if(transform.parent != null) {
            _parentRectTransform = transform.parent.GetComponent<RectTransform>();
        } else {
            Debug.LogError("DynamicGridScaler must have a parent RectTransform!");
        }
    }

    public void UpdateGridDimensions(int columns, int rows, float cardAspectRatio) {
        _columns = columns;
        _rows = rows;
        _cardAspectRatio = (cardAspectRatio <= 0) ? 1f : cardAspectRatio; // Safety check

        _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridLayoutGroup.constraintCount = columns;

        CalculateLayout();
    }

    // This is a built-in Unity callback
    private void OnRectTransformDimensionsChange() {
        if(_columns > 0 && _rows > 0) {
            CalculateLayout();
        }
    }

    private void CalculateLayout() {
        if(_parentRectTransform == null || _columns == 0 || _rows == 0) return;

        float parentWidth = _parentRectTransform.rect.width;
        float parentHeight = _parentRectTransform.rect.height;
        float smallestParentDimension = Mathf.Min(parentWidth, parentHeight);

        // --- 1. Calculate and Apply Global Padding ---
        float padding = smallestParentDimension * _overallPaddingRatio;
        _gridLayoutGroup.padding.left = Mathf.RoundToInt(padding);
        _gridLayoutGroup.padding.right = Mathf.RoundToInt(padding);
        _gridLayoutGroup.padding.top = Mathf.RoundToInt(padding);
        _gridLayoutGroup.padding.bottom = Mathf.RoundToInt(padding);

        // --- 2. Calculate Cell Size based on Aspect Ratio ---
        float paddingH = _gridLayoutGroup.padding.left + _gridLayoutGroup.padding.right;
        float paddingV = _gridLayoutGroup.padding.top + _gridLayoutGroup.padding.bottom;

        float availableWidth = parentWidth - paddingH;
        float availableHeight = parentHeight - paddingV;

        // Find the largest cell width that fits both constraints, respecting aspect and spacing ratios.
        // Let cw = cell width, s = spacing.
        // Assume spacing (s) is based on cell width: s = cw * _spacingRatio

        // Constraint 1: Fit Width
        // Total width = (cols * cw) + ( (cols - 1) * s )
        // Total width = cw * (cols + (cols - 1) * _spacingRatio)
        float widthUnit = _columns + (_columns - 1) * _spacingRatio;
        float cellWidth_fromWidth = availableWidth / widthUnit;

        // Constraint 2: Fit Height
        // Let ch = cell height. ch = cw / _cardAspectRatio
        // Total height = (rows * ch) + ( (rows - 1) * s )
        // Total height = (rows * (cw / _cardAspectRatio)) + ( (rows - 1) * cw * _spacingRatio )
        // Total height = cw * ( (rows / _cardAspectRatio) + (rows - 1) * _spacingRatio )
        float heightUnit = (_rows / _cardAspectRatio) + (_rows - 1) * _spacingRatio;
        float cellWidth_fromHeight = (heightUnit <= 0) ? float.MaxValue : (availableHeight / heightUnit);

        // To fit *both* constraints, we must use the smaller of the two calculated cell widths.
        float finalCellWidth = Mathf.Min(cellWidth_fromWidth, cellWidth_fromHeight);
        float finalCellHeight = finalCellWidth / _cardAspectRatio;

        // --- 3. Calculate and Apply Spacing ---
        float finalSpacing = finalCellWidth * _spacingRatio;
        _gridLayoutGroup.spacing = new Vector2(finalSpacing, finalSpacing);

        // --- 4. Apply Cell Size ---
        _gridLayoutGroup.cellSize = new Vector2(finalCellWidth, finalCellHeight);

        // --- 5. Center the Grid Container ---
        float spacingH = finalSpacing * (_columns - 1);
        float spacingV = finalSpacing * (_rows - 1);

        float totalGridWidth = (_columns * finalCellWidth) + spacingH + paddingH;
        float totalGridHeight = (_rows * finalCellHeight) + spacingV + paddingV;

        _rectTransform.sizeDelta = new Vector2(totalGridWidth - parentWidth, totalGridHeight - parentHeight);
        _rectTransform.anchoredPosition = Vector2.zero;
    }
}