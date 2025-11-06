using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class GameStateManager : MonoBehaviour {

    private Queue<Card> _flipQueue = new Queue<Card>();
    private List<Card> _cardsBeingCompared = new List<Card>();
    private GameManager _gameManager;
    private ScoreManager _scoreManager;
    private SoundManager _soundManager;
    private UIManager _uiManager;
    private List<Card> _activeCards;

    private int _totalPairs;
    private int _matchedPairs;
    private bool _isGameplayActive = false;
    private const float MISMATCH_DELAY = 0.5f;

    private WaitForSeconds _mismatchDelayWait;

    void Awake() {
        Services.Register(this);
    }

    void Start() {
        _gameManager = Services.Get<GameManager>();
        _scoreManager = Services.Get<ScoreManager>();
        _soundManager = Services.Get<SoundManager>();
        _uiManager = Services.Get<UIManager>();
        _mismatchDelayWait = new WaitForSeconds(MISMATCH_DELAY);
    }

    public void StartGameplay(int totalPairs, List<Card> cards) {
        _totalPairs = totalPairs;
        _matchedPairs = 0;
        _isGameplayActive = false;
        _flipQueue.Clear();
        _cardsBeingCompared.Clear();
        _activeCards = cards;
        _scoreManager.ResetScore();
    }

    public void StartMemorizePhase(float duration) {
        StartCoroutine(RunMemorizePhase(duration));
    }

    private IEnumerator RunMemorizePhase(float duration) {
        _isGameplayActive = false;

        yield return StartCoroutine(WaitForAllCardMoves());
        CircularTimer timer = _uiManager.GetMemorizeTimer();

        if(duration > 0) {
            foreach(Card card in _activeCards) {
                card.SetFaceUpInstant();
            }

            if(timer != null) {
                timer.StartTimer(duration);
                yield return new WaitUntil(() => timer.IsRunning == false);
            } else {
                Debug.LogWarning("GameStateManager: No CircularTimer assigned to UIManager. Using WaitForSeconds fallback.");
                yield return new WaitForSeconds(duration);
            }
        }

        foreach(Card card in _activeCards) {
            card.FlipDown();
        }

        yield return StartCoroutine(WaitForAllCardFlips());

        foreach(Card card in _activeCards) {
            card.SetInteractable(true);
        }

        _isGameplayActive = true;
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

    private IEnumerator WaitForAllCardMoves() {
        bool allDone = false;
        while(!allDone) {
            allDone = true;
            if(_activeCards == null) break; // Safety check

            foreach(Card card in _activeCards) {
                if(card.IsMoving) {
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
        if(!_isGameplayActive || _flipQueue.Contains(card) || _cardsBeingCompared.Contains(card)) {
            return;
        }

        _soundManager.PlaySound(SoundManager.SoundType.FLIP);
        _flipQueue.Enqueue(card);
        card.FlipUp();
    }

    void Update() {
        if(_isGameplayActive == false) return;

        if(_cardsBeingCompared.Count == 0 && _flipQueue.Count >= 2) {
            // Pull the next two cards from the queue to be compared
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            _cardsBeingCompared.Add(_flipQueue.Dequeue());
            StartCoroutine(DoComparison(_cardsBeingCompared[0], _cardsBeingCompared[1]));
        }
    }

    private IEnumerator DoComparison(Card c1, Card c2) {
        yield return _mismatchDelayWait;

        if(c1.CardData.CardID == c2.CardData.CardID) {
            // Match
            _matchedPairs++;
            c1.SetMatched();
            c2.SetMatched();

            _scoreManager.RegisterMatch();

            _soundManager.PlaySound(SoundManager.SoundType.MATCH);

            if(_matchedPairs >= _totalPairs) {
                // Level Complete
                _isGameplayActive = false;
                _soundManager.PlaySound(SoundManager.SoundType.GAMEOVER);
                _gameManager.ChangeState(GameManager.GameState.LEVEL_COMPLETE);
            }
        } else {
            // Mismatch
            _soundManager.PlaySound(SoundManager.SoundType.MISMATCH);
            _scoreManager.RegisterMismatch();

            c1.FlipDown();
            c2.FlipDown();
        }

        _cardsBeingCompared.Clear();
    }
}