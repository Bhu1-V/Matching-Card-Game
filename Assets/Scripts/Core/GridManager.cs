using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI; // Required for GridLayoutGroup

/// <summary>
/// Handles generation and layout of the card grid.
/// </summary>
public class GridManager : MonoBehaviour {

    [Tooltip("The parent object that has the GridLayoutGroup component")]
    [SerializeField] private Transform _gridContainer;

    [Tooltip("A list of all unique CardData ScriptableObjects to be used in the game")]
    [SerializeField] private List<CardData> _allCardData;

    private CardPool _cardPool;
    private List<Card> _activeCards = new List<Card>();

    private GridLayoutGroup _gridLayoutGroup;
    private DynamicGridScaler _gridScaler;

    private static System.Random _rng = new System.Random();

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _cardPool = Services.Get<CardPool>();
        _gridLayoutGroup = _gridContainer.GetComponent<GridLayoutGroup>();
        _gridScaler = _gridContainer.GetComponent<DynamicGridScaler>();
    }

    /// <summary>
    /// Clears the existing grid and generates a new one.
    /// </summary>
    public void GenerateGrid(int columns, int rows) {
        ClearGrid();

        // Update the grid scaler with the new dimensions
        if(_gridScaler != null) {
            _gridScaler.UpdateGridDimensions(columns, rows);
        } else {
            Debug.LogError("GridManager: DynamicGridScaler component not found on grid container!");
        }

        int totalCards = columns * rows;
        int pairCount = totalCards / 2;

        if(_allCardData.Count < pairCount) {
            Debug.LogError("GridManager: Not enough unique CardData to build the grid!");
            return;
        }

        // 1. Create the deck
        List<CardData> deck = new List<CardData>(totalCards);
        List<CardData> uniqueCards = _allCardData.OrderBy(c => _rng.Next()).Take(pairCount).ToList();

        deck.AddRange(uniqueCards);
        deck.AddRange(uniqueCards);

        // 2. Shuffle the deck
        Shuffle(deck);

        // 3. Instantiate and initialize cards
        for(int i = 0; i < totalCards; i++) {
            Card card = _cardPool.Get();
            card.transform.SetParent(_gridContainer);
            card.Initialize(deck[i]);
            _activeCards.Add(card);
        }
    }

    /// <summary>
    /// Returns all active cards to the pool.
    /// </summary>
    public void ClearGrid() {
        foreach(Card card in _activeCards) {
            _cardPool.Return(card);
        }
        _activeCards.Clear();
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