using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;

public class GridManager : MonoBehaviour {

    [SerializeField] private Transform _gridContainer;
    [SerializeField] private List<CardData> _allCardData;


    [Header("Animation")]
    [Tooltip("The start position for cards when animating onto the grid.")]
    [SerializeField] private RectTransform _animationStartPoint;
    [Tooltip("The staggered delay for each card animating in.")]
    [SerializeField] private float _cardAnimDelay = 0.05f;

    private CardPool _cardPool;
    private List<Card> _activeCards = new List<Card>();

    private GridLayoutGroup _gridLayoutGroup;
    private DynamicGridScaler _gridScaler;

    private static System.Random _rng = new System.Random();

    void Awake() {
        Services.Register(this);
        _gridLayoutGroup = _gridContainer.GetComponent<GridLayoutGroup>();
        if(_gridLayoutGroup == null) {
            Debug.LogError("GridManager: GridLayoutGroup component not found on grid container!");
        }

        _gridScaler = _gridContainer.GetComponent<DynamicGridScaler>();
        if(_gridScaler == null) {
            Debug.LogError("GridManager: DynamicGridScaler component not found on grid container!");
        }
    }

    void Start() {
        _cardPool = Services.Get<CardPool>();
    }

    public List<Card> GenerateGrid(int columns, int rows) {
        ClearGrid();

        // --- 1. Get Aspect Ratio ---
        float cardAspectRatio = 1f; // Default to 1:1
        if(_allCardData != null && _allCardData.Count > 0 && _allCardData[0] != null && _allCardData[0].CardFaceSprite != null) {
            Sprite sprite = _allCardData[0].CardFaceSprite;
            if(sprite.rect.height > 0) {
                cardAspectRatio = sprite.rect.width / sprite.rect.height;
            } else {
                Debug.LogWarning("GridManager: Card Face Sprite's rect height is zero, defaulting to 1:1 aspect ratio.");
            }
        } else {
            Debug.LogWarning("GridManager: _allCardData is not set up, defaulting to 1:1 aspect ratio.");
        }

        // --- 2. Calculate Layout ---
        // Force the scaler to calculate layout values
        _gridScaler.UpdateGridDimensions(columns, rows, cardAspectRatio);

        // Get values DIRECTLY from scaler to avoid race condition
        var (cellSize, spacing) = _gridScaler.GetCalculatedLayout();

        // --- 3. Disable LayoutGroup for Animation ---
        // We will position cards manually.
        _gridLayoutGroup.enabled = false;

        // --- 4. Calculate Grid Dimensions ---
        // (Assuming grid pivot is 0.5, 0.5 - center)
        float gridWidth = (columns * cellSize.x) + ((columns - 1) * spacing.x);
        float gridHeight = (rows * cellSize.y) + ((rows - 1) * spacing.y);

        // Top-left card's center position
        float startX = -gridWidth / 2 + cellSize.x / 2;
        float startY = gridHeight / 2 - cellSize.y / 2;

        int totalCards = columns * rows;
        int pairCount = totalCards / 2;

        if(_allCardData.Count < pairCount) {
            Debug.LogError($"GridManager: Not enough unique CardData to build the grid! Requires {pairCount}, but only {_allCardData.Count} exist.");
            return _activeCards;
        }

        // --- 5. Create and Shuffle the Deck ---
        List<CardData> deck = new List<CardData>(totalCards);
        // Get a random subset of unique cards
        List<CardData> uniqueCards = _allCardData.OrderBy(c => _rng.Next()).Take(pairCount).ToList();

        deck.AddRange(uniqueCards);
        deck.AddRange(uniqueCards);

        Shuffle(deck);

        // --- 6. Set Animation Start Position ---
        Vector2 startPos = Vector2.zero;
        if(_animationStartPoint != null) {
            // Get the start point relative to the grid container's pivot
            startPos = _gridContainer.InverseTransformPoint(_animationStartPoint.position);
        }

        // --- 7. Instantiate, Position, and Animate Cards ---
        for(int i = 0; i < totalCards; i++) {
            // Calculate this card's final grid position
            int col = i % columns;
            int row = i / columns;
            float xPos = startX + col * (cellSize.x + spacing.x);
            float yPos = startY - row * (cellSize.y + spacing.y);
            Vector2 targetPos = new Vector2(xPos, yPos);

            Card card = _cardPool.Get();
            card.transform.SetParent(_gridContainer);
            card.transform.localScale = Vector3.one;

            RectTransform cardRect = card.RectTransform;
            if(cardRect != null) {
                cardRect.anchorMin = new Vector2(0.5f, 0.5f);
                cardRect.anchorMax = new Vector2(0.5f, 0.5f);
                cardRect.pivot = new Vector2(0.5f, 0.5f);
                cardRect.sizeDelta = cellSize;

                cardRect.anchoredPosition = startPos;
            }

            // Initialize it (sets sprite, etc.)
            card.Initialize(deck[i]);

            // Tell it to animate to its target position
            card.AnimateMoveTo(targetPos, i * _cardAnimDelay);

            _activeCards.Add(card);
        }

        return _activeCards;
    }

    public void ClearGrid() {
        if(_cardPool == null) return;
        foreach(Card card in _activeCards) {
            _cardPool.Return(card);
        }
        _activeCards.Clear();

        if(_gridLayoutGroup != null) {
            _gridLayoutGroup.enabled = true;
        }
    }

    private void Shuffle<T>(List<T> list) {
        int n = list.Count;
        while(n > 1) {
            n--;
            int k = _rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}