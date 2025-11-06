using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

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
    private bool _isShowingHelp;
    private bool _isGameplayActive = false;
    private const float MISMATCH_DELAY = 0.5f;
    private const int HELP_COST = 25;

    private WaitForSeconds _mismatchDelayWait;
    public bool IsShowingHelp => _isShowingHelp;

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

    public void StopGameplay() {
        _isGameplayActive = false;
        _isShowingHelp = false;

        StopAllCoroutines();

        // Clear flip queue and cards being compared
        _flipQueue.Clear();
        _cardsBeingCompared.Clear();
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

    public void ShowHelp() {
        if(_isShowingHelp || !_isGameplayActive) {
            return; // Already running help or gameplay not active
        }
        StartCoroutine(ShowHelpCoroutine());
    }

    private IEnumerator ShowHelpCoroutine() {
        _isShowingHelp = true;
        _isGameplayActive = false;

        if(_scoreManager != null) {
            // Define the cost here, or you could get this from ScoreManager settings.
            _scoreManager.ApplyPenalty(HELP_COST);
        }

        const float flipDuration = 0.3f;
        List<Card> cardsToFlip = new List<Card>();

        // 1. Find all unmatched, face-down cards and flip them UP
        foreach(Card card in _activeCards) {
            if(card == null || !card.gameObject.activeInHierarchy) continue;

            // We identify "unmatched" cards by checking if their button is interactable
            Button cardButton = card.GetComponent<Button>();
            if(cardButton != null && cardButton.interactable && !card.IsFaceUp) {
                cardsToFlip.Add(card);
                card.FlipUp();
            }
        }

        // 2. Wait for flip-up animations to finish
        if(cardsToFlip.Count > 0) {
            yield return new WaitForSeconds(flipDuration + 0.1f); // Wait for anim
        }

        // 3. Wait for the 2-second "help" view
        yield return new WaitForSeconds(2.0f);

        // 4. Flip all those cards back DOWN
        foreach(Card card in cardsToFlip) {
            if(card != null && card.gameObject.activeInHierarchy) {
                card.FlipDown();
            }
        }

        // 5. Wait for flip-down animations to finish
        if(cardsToFlip.Count > 0) {
            yield return new WaitForSeconds(flipDuration + 0.1f);
        }

        // 6. Resume gameplay
        _isShowingHelp = false;
        _isGameplayActive = true;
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