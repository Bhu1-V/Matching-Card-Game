using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreDisplay : MonoBehaviour {

    [SerializeField] private TextMeshProUGUI _scoreText;
    private ScoreManager _scoreManager;

    void Awake() {
        if(_scoreText == null) {
            _scoreText = GetComponent<TextMeshProUGUI>();
        }
    }

    void Start() {
        _scoreManager = Services.Get<ScoreManager>();
        if(_scoreManager != null) {
            _scoreManager.OnScoreChanged += UpdateScoreText;
            UpdateScoreText(_scoreManager.CurrentScore);
        }
    }

    void OnDestroy() {
        if(_scoreManager != null) {
            _scoreManager.OnScoreChanged -= UpdateScoreText;
        }
    }

    private void UpdateScoreText(int score) {
        if(_scoreText != null) {
            _scoreText.text = $"Score: {score}";
        }
    }
}