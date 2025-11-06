using UnityEngine;
using TMPro;
using System.Collections;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreDisplay : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI _scoreText;
    [Tooltip("Optional: Text element to display the current combo.")]
    [SerializeField] private TextMeshProUGUI _comboText;

    private ScoreManager _scoreManager;
    private Coroutine _comboFadeCoroutine;
    private Coroutine _scoreTweenCoroutine;
    private int _displayedScore;

    void Awake() {
        if(_scoreText == null) {
            _scoreText = GetComponent<TextMeshProUGUI>();
        }
        if(_comboText != null) {
            _comboText.gameObject.SetActive(false);
        }
    }

    void Start() {
        _scoreManager = Services.Get<ScoreManager>();
        if(_scoreManager != null) {
            // Subscribe to score and combo events
            _scoreManager.OnScoreChanged += UpdateScoreText;
            _scoreManager.OnComboChanged += UpdateComboText;
            _scoreManager.OnScoreReset += HandleScoreReset;

            // Initialize text
            UpdateScoreText(_scoreManager.CurrentScore);
            UpdateComboText(_scoreManager.CurrentCombo);
        }
    }

    void OnDestroy() {
        if(_scoreManager != null) {
            // Unsubscribe to prevent memory leaks
            _scoreManager.OnScoreChanged -= UpdateScoreText;
            _scoreManager.OnComboChanged -= UpdateComboText;
            _scoreManager.OnScoreReset -= HandleScoreReset;
        }
    }

    private void UpdateScoreText(int newScore) {
        if(_scoreText == null) return;
        
        if(_scoreTweenCoroutine != null) {
            StopCoroutine(_scoreTweenCoroutine);
        }

        _scoreTweenCoroutine = StartCoroutine(AnimateScoreCoroutine(_displayedScore, newScore));
    }

    private IEnumerator AnimateScoreCoroutine(int startScore, int targetScore) {
        const float duration = 1.0f;
        float time = 0f;

        while(time < duration) {
            time += Time.deltaTime;

            float t = time / duration;

            t = t * t * (3f - 2f * t); // Smoothstep for smoother animation

            _displayedScore = Mathf.RoundToInt(Mathf.Lerp(startScore, targetScore, t));

            _scoreText.SetText("Score: {0}", _displayedScore);

            yield return null;
        }

        _displayedScore = targetScore;
        _scoreText.SetText("Score: {0}", _displayedScore);

        _scoreTweenCoroutine = null;
    }

    private void HandleScoreReset() {
        if(_scoreText == null) return;

        // Stop any active tweens
        if(_scoreTweenCoroutine != null) {
            StopCoroutine(_scoreTweenCoroutine);
            _scoreTweenCoroutine = null;
        }

        // Instantly set the score to 0
        _displayedScore = 0;
        _scoreText.SetText("Score: 0");
    }

    private void UpdateComboText(int combo) {
        if(_comboText == null) return;

        if(combo <= 1) {
            _comboText.gameObject.SetActive(false);
            if(_comboFadeCoroutine != null) {
                StopCoroutine(_comboFadeCoroutine);
                _comboFadeCoroutine = null;
            }
        } else {
            _comboText.gameObject.SetActive(true);
            _comboText.SetText("{0}x Combo!", combo);
            _comboText.alpha = 1f;

            if(_comboFadeCoroutine != null) StopCoroutine(_comboFadeCoroutine);
            _comboFadeCoroutine = StartCoroutine(FadeComboText());
        }
    }

    private IEnumerator FadeComboText() {
        // Wait for 1 second
        yield return new WaitForSeconds(1.0f);

        float duration = 0.5f;
        float time = 0f;

        while(time < duration) {
            time += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, time / duration);
            _comboText.alpha = alpha;
            yield return null;
        }

        _comboText.gameObject.SetActive(false);
        _comboFadeCoroutine = null;
    }
}