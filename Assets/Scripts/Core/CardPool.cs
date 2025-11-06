using System.Collections.Generic;
using UnityEngine;

public class CardPool : MonoBehaviour {
    [Tooltip("The Card prefab to be pooled")]
    [SerializeField] private Card _cardPrefab;
    [Tooltip("The number of cards to create at startup")]
    [SerializeField] private int _initialPoolSize = 30;

    [Space]
    [Tooltip("How many new cards to create when the pool runs out. Set to 1 to grow one-by-one.")]
    [SerializeField] private int _growAmount = 10;

    private Queue<Card> _pool = new Queue<Card>();
    private HashSet<int> _poolElementsIDSet = new HashSet<int>();

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        // Prewarm the pool with the initial amount
        GrowPool(_initialPoolSize);
    }

    private void GrowPool(int amount) {
        for(int i = 0; i < amount; i++) {
            Card card = Instantiate(_cardPrefab, transform);
            card.gameObject.SetActive(false);
            _pool.Enqueue(card);
            bool hasAddedIDFromSet = _poolElementsIDSet.Add(card.GetInstanceID());
            if(!hasAddedIDFromSet) {
                Debug.LogError($"CardPool: Internal error - tried to add card '{card.name}' which is already tracked in the pool ID set!", card);
            }
        }
    }

    public Card Get() {
        if(_pool.Count == 0) {
            Debug.LogWarning($"CardPool: Pool was empty. Growing by {_growAmount} cards.");
            GrowPool(_growAmount);
        }

        Card card = _pool.Dequeue();
        bool hasRemovedIDFromSet = _poolElementsIDSet.Remove(card.GetInstanceID());
        if(!hasRemovedIDFromSet) {
            Debug.LogError($"CardPool: Internal error - tried to get card '{card.name}' which was not tracked in the pool ID set!", card);
        }
        card.gameObject.SetActive(true);
        return card;
    }

    public void Return(Card card) {
        if(card == null) return;

        bool hasAddedID = _poolElementsIDSet.Add(card.GetInstanceID());

        if(!hasAddedID) {
            Debug.LogWarning($"CardPool: Tried to return card '{card.name}' which is already in the pool! Ignoring.", card);
            return;
        }

        card.gameObject.SetActive(false);
        card.transform.SetParent(transform);
        _pool.Enqueue(card);
    }
}