using UnityEngine;
using System.Collections.Generic;

public class CardPool : MonoBehaviour {
    [Tooltip("The Card prefab to be pooled")]
    [SerializeField] private Card _cardPrefab;
    [Tooltip("The number of cards to create at startup")]
    [SerializeField] private int _initialPoolSize = 30;

    private Queue<Card> _pool = new Queue<Card>();

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        PrewarmPool();
    }

    private void PrewarmPool() {
        for(int i = 0; i < _initialPoolSize; i++) {
            CreateAndPoolCard();
        }
    }

    private Card CreateAndPoolCard() {
        Card card = Instantiate(_cardPrefab, transform);
        card.gameObject.SetActive(false);
        _pool.Enqueue(card);
        return card;
    }

    public Card Get() {
        if(_pool.Count == 0) {
            Debug.LogWarning($"CardPool: Pool was empty. Instantiating a new card.");
            CreateAndPoolCard();
        }

        Card card = _pool.Dequeue();
        card.gameObject.SetActive(true);
        return card;
    }

    public void Return(Card card) {
        card.gameObject.SetActive(false);
        card.transform.SetParent(transform);
        _pool.Enqueue(card);
    }
}