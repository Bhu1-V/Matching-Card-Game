using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GameStateManager : MonoBehaviour {

    private Queue<Card> _flipQueue = new Queue<Card>();
    private List<Card> _cardsBeingCompared = new List<Card>();
    private GameManager _gameManager;
    private ScoreManager _scoreManager;
    private SoundManager _soundManager;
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
        _soundManager = Services.Get<SoundManager>();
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
            foreach(Card card in _activeCards) {
                card.SetFaceUpInstant();
            }
            yield return new WaitForSeconds(duration);
        }

        foreach(Card card in _activeCards) {
            card.FlipDown();
        }

        yield return StartCoroutine(WaitForAllCardFlips());

        foreach(Card card in _activeCards) {
            card.SetInteractable(true);
        }

        _canFlip = true;
        _gameManager.ChangeState(GameManager.GameState.GAMEPLAY);
    }

    private IEnumerator WaitForAllCardFlips() {
        bool allDone = false;
        while(!allDone) {
            allDone = true;
            foreach(Card card in _activeCards) {
                if(card.IsFlipping) {
                    allDone = false;
                    break;
                }
            }
            if(!allDone) {
                yield return null;
            }
        }
    }

    public void CardWasFlipped(Card card) {
        if(!_canFlip || _flipQueue.Contains(card) || _cardsBeingCompared.Contains(card)) {
            return;
        }

        _soundManager.PlaySound(SoundManager.SoundType.FLIP);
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
            // Match
            _matchedPairs++;
            c1.SetMatched();
            c2.SetMatched();
            _scoreManager.AddScore(SCORE_PER_MATCH);
            _soundManager.PlaySound(SoundManager.SoundType.MATCH);

            if(_matchedPairs >= _totalPairs) {
                // Level Complete
                _soundManager.PlaySound(SoundManager.SoundType.GAMEOVER);
                _gameManager.ChangeState(GameManager.GameState.LEVEL_COMPLETE);
            }
        } else {
            // Mismatch
            _soundManager.PlaySound(SoundManager.SoundType.MISMATCH);
            c1.FlipDown();
            c2.FlipDown();
        }

        _cardsBeingCompared.Clear();
        _canFlip = true;
    }
}