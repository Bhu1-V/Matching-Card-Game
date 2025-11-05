using UnityEngine;
using System.Collections;
using UnityEngine.UI; // Required for Image and Button

[RequireComponent(typeof(Button))]
public class Card : MonoBehaviour {
    [Tooltip("The Image component for the card's face")]
    [SerializeField] private Image _cardFace;
    [Tooltip("The Image component for the card's back")]
    [SerializeField] private Image _cardBack;

    private Button _button;
    private GameStateManager _gameStateManager;

    public CardData CardData { get; private set; }

    private bool _isFaceUp = false;
    private Coroutine _flipCoroutine;
    private const float FLIP_DURATION = 0.3f;

    void Awake() {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(OnCardClicked);
        _gameStateManager = Services.Get<GameStateManager>();
    }

    public void Initialize(CardData cardData) {
        CardData = cardData;
        _cardFace.sprite = cardData.CardFaceSprite;

        // Start face down
        _isFaceUp = false;
        _cardBack.enabled = true;
        _cardFace.enabled = false;
        transform.localEulerAngles = Vector3.zero;

        // Ensure card is interactable on init
        _button.interactable = true;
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

    /// <summary>
    /// Visually "locks" the card when a match is found.
    /// </summary>
    public void SetMatched() {
        _button.interactable = false;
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

            // Swap sprite at 90-degree midpoint
            if(angle >= 90f && !swapped) {
                swapped = true;
                bool isFlippingUp = (endAngle == 180f);
                _cardBack.enabled = !isFlippingUp;
                _cardFace.enabled = isFlippingUp;
            }
            yield return null;
        }

        transform.localEulerAngles = new Vector3(0, endAngle, 0);
        _flipCoroutine = null;
    }
}