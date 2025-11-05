using UnityEngine;
using System.Collections.Generic;
using System.Collections;

/// <summary>
/// Manages the game's flow with FSM.
/// </summary>
public class GameStateManager : MonoBehaviour {

    private Queue<Card> _flipQueue = new Queue<Card>();
    private List<Card> _cardsBeingCompared = new List<Card>();
    private GameManager _gameManager;

    private int _totalPairs;
    private int _matchedPairs;
    private bool _canFlip = true;
    private const float MISMATCH_DELAY = 0.5f;

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _gameManager = Services.Get<GameManager>();
    }

    /// <summary>
    /// Called by GameManager to reset the state for a new level.
    /// </summary>
    public void StartGameplay(int totalPairs) {
        _totalPairs = totalPairs;
        _matchedPairs = 0;
        _canFlip = true;
        _flipQueue.Clear();
        _cardsBeingCompared.Clear();
    }

    /// <summary>
    /// Called by a Card when it is clicked.
    /// </summary>
    public void CardWasFlipped(Card card) {
        if(!_canFlip || _flipQueue.Contains(card) || _cardsBeingCompared.Contains(card)) {
            return;
        }

        _flipQueue.Enqueue(card);
        card.FlipUp();
    }

    // Processes the flip queue and comparison logic
    void Update() {
        if(_canFlip == false) return;

        if(_cardsBeingCompared.Count == 0 && _flipQueue.Count >= 2) {
            _canFlip = false; // Lock input while comparing
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            StartCoroutine(DoComparison(_cardsBeingCompared[0], _cardsBeingCompared[1]));
        }
    }

    private IEnumerator DoComparison(Card c1, Card c2) {
        yield return new WaitForSeconds(MISMATCH_DELAY);

        if(c1.CardData.CardID == c2.CardData.CardID) {
            // MATCH
            _matchedPairs++;
            c1.SetMatched();
            c2.SetMatched();

            if(_matchedPairs >= _totalPairs) {
                _gameManager.ChangeState(GameManager.GameState.LEVEL_COMPLETE);
            }
        } else {
            // MISMATCH
            c1.FlipDown();
            c2.FlipDown();
        }

        _cardsBeingCompared.Clear();
        _canFlip = true; // Unlock input
    }
}