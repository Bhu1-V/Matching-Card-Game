using UnityEngine;
using System.Collections;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class Card : MonoBehaviour {
    [SerializeField] private Image _cardFace;
    [SerializeField] private Image _cardBack;

    private Button _button;
    private GameStateManager _gameStateManager;

    public CardData CardData { get; private set; }

    private bool _isFaceUp = false;
    public bool IsFaceUp => _isFaceUp;
    private Coroutine _flipCoroutine;
    private RectTransform _rectTransform;

    public RectTransform RectTransform { get { return _rectTransform; } }
    private const float FLIP_DURATION = 0.3f;

    private Coroutine _moveCoroutine;
    private const float MOVE_DURATION = 0.4f;

    public bool IsFlipping => _flipCoroutine != null;
    public bool IsMoving => _moveCoroutine != null;

    private void OnEnable() {
        _rectTransform.localScale = Vector3.one;
    }

    void Awake() {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnCardClicked);
        _rectTransform = GetComponent<RectTransform>();

    }

    void Start() {
        _gameStateManager = Services.Get<GameStateManager>();
    }

    public void Initialize(CardData cardData) {
        CardData = cardData;
        _cardFace.sprite = cardData.CardFaceSprite;
        _rectTransform.localScale = Vector3.one;

        SetFaceDownInstant();
        _button.interactable = false;
    }

    private void OnCardClicked() {
        if(_isFaceUp) return;
        _gameStateManager.CardWasFlipped(this);
    }

    public void FlipUp() {
        if(_isFaceUp) return;
        _isFaceUp = true;
        StartOrStopCoroutine(0f, 180f);
    }

    public void FlipDown() {
        if(!_isFaceUp) return;
        _isFaceUp = false;
        StartOrStopCoroutine(180f, 0f);
    }

    public void SetMatched() {
        _button.interactable = false;
    }

    public void SetFaceUpInstant() {
        _isFaceUp = true;
        _cardBack.enabled = false;
        _cardFace.enabled = true;
        transform.localEulerAngles = new Vector3(0, 180f, 0);
        if(_flipCoroutine != null) StopCoroutine(_flipCoroutine);
    }

    public void SetFaceDownInstant() {
        _isFaceUp = false;
        _cardBack.enabled = true;
        _cardFace.enabled = false;
        transform.localEulerAngles = Vector3.zero;
        if(_flipCoroutine != null) StopCoroutine(_flipCoroutine);
    }

    public void SetInteractable(bool interactable) {
        _button.interactable = interactable;
    }

    /// <summary>
    /// Animates the card from its current position to a target grid position.
    /// </summary>
    /// <param name="targetPosition">The final anchoredPosition.</param>
    /// <param name="delay">The delay before starting the animation.</param>
    public void AnimateMoveTo(Vector2 targetPosition, float delay) {
        if(_moveCoroutine != null) {
            StopCoroutine(_moveCoroutine);
        }
        _moveCoroutine = StartCoroutine(MoveCoroutine(targetPosition, delay));
    }

    private IEnumerator MoveCoroutine(Vector2 targetPosition, float delay) {
        if(delay > 0) {
            yield return new WaitForSeconds(delay);
        }

        float time = 0f;
        Vector2 startPos = _rectTransform.anchoredPosition;

        while(time < MOVE_DURATION) {
            time += Time.deltaTime;
            float t = time / MOVE_DURATION;
            // Simple ease-out (t * (2 - t))
            float easedT = t * (2 - t);

            _rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPosition, easedT);
            yield return null;
        }

        _rectTransform.anchoredPosition = targetPosition;
        _moveCoroutine = null;
    }

    private void StartOrStopCoroutine(float startAngle, float endAngle) {
        if(_flipCoroutine != null) {
            StopCoroutine(_flipCoroutine);
        }
        _flipCoroutine = StartCoroutine(AnimateFlip(startAngle, endAngle));
    }

    private IEnumerator AnimateFlip(float startAngle, float endAngle) {
        float time = 0f;
        bool swapped = false;

        while(time < FLIP_DURATION) {
            time += Time.deltaTime;
            float t = time / FLIP_DURATION;

            float angle = Mathf.Lerp(startAngle, endAngle, t);
            transform.localEulerAngles = new Vector3(0, angle, 0);

            if((endAngle == 180f && angle >= 90f && !swapped) || (endAngle == 0f && angle <= 90f && !swapped && startAngle == 180f)) {
                swapped = true;
                bool isFlippingUp = (angle >= 90f);
                _cardBack.enabled = !isFlippingUp;
                _cardFace.enabled = isFlippingUp;
            }
            yield return null;
        }

        transform.localEulerAngles = new Vector3(0, endAngle, 0);
        _flipCoroutine = null;
    }
}