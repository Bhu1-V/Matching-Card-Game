using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GameStateManager : MonoBehaviour {

    private Queue<Card> _flipQueue = new Queue<Card>();
    private List<Card> _cardsBeingCompared = new List<Card>();
    private GameManager _gameManager;
    private ScoreManager _scoreManager;
    private List<Card> _activeCards;

    private int _totalPairs;
    private int _matchedPairs;
    private bool _canFlip = false;
    private const float MISMATCH_DELAY = 0.5f;
    private const int SCORE_PER_MATCH = 100;

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _gameManager = Services.Get<GameManager>();
        _scoreManager = Services.Get<ScoreManager>();
    }

    public void StartGameplay(int totalPairs, List<Card> cards) {
        _totalPairs = totalPairs;
        _matchedPairs = 0;
        _canFlip = false;
        _flipQueue.Clear();
        _cardsBeingCompared.Clear();
        _activeCards = cards;
        _scoreManager.ResetScore();
    }

    public void StartMemorizePhase(float duration) {
        StartCoroutine(RunMemorizePhase(duration));
    }

    private IEnumerator RunMemorizePhase(float duration) {
        _canFlip = false;

        if(duration > 0) {
            // Show all cards
            foreach(Card card in _activeCards) {
                card.SetFaceUpInstant();
            }

            // Wait for the specified duration
            yield return new WaitForSeconds(duration);
        }

        // Start the flip-down animation for all cards
        foreach(Card card in _activeCards) {
            card.FlipDown();
        }

        // Wait for ALL animations to complete
        yield return StartCoroutine(WaitForAllCardFlips());

        // Now that all cards are face-down, enable interaction
        foreach(Card card in _activeCards) {
            card.SetInteractable(true);
        }

        // Unlock input and move to the main GAMEPLAY state
        _canFlip = true;
        _gameManager.ChangeState(GameManager.GameState.GAMEPLAY);
    }

    private IEnumerator WaitForAllCardFlips() {
        bool allDone = false;
        while(!allDone) {
            allDone = true; // Assume all are done
            foreach(Card card in _activeCards) {
                if(card.IsFlipping) {
                    allDone = false; // Found one still flipping
                    break;
                }
            }
            if(!allDone) {
                yield return null; // Wait for the next frame
            }
        }
    }

    public void CardWasFlipped(Card card) {
        if(!_canFlip || _flipQueue.Contains(card) || _cardsBeingCompared.Contains(card)) {
            return;
        }

        _flipQueue.Enqueue(card);
        card.FlipUp();
    }

    void Update() {
        if(_canFlip == false) return;

        if(_cardsBeingCompared.Count == 0 && _flipQueue.Count >= 2) {
            _canFlip = false;
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            StartCoroutine(DoComparison(_cardsBeingCompared[0], _cardsBeingCompared[1]));
        }
    }

    private IEnumerator DoComparison(Card c1, Card c2) {
        yield return new WaitForSeconds(MISMATCH_DELAY);

        if(c1.CardData.CardID == c2.CardData.CardID) {
            _matchedPairs++;
            c1.SetMatched();
            c2.SetMatched();
            _scoreManager.AddScore(SCORE_PER_MATCH); 

            if(_matchedPairs >= _totalPairs) {
                _gameManager.ChangeState(GameManager.GameState.LEVEL_COMPLETE);
            }
        } else {
            c1.FlipDown();
            c2.FlipDown();
        }

        _cardsBeingCompared.Clear();
        _canFlip = true;
    }
}