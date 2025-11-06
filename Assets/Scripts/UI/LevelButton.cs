using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private TextMeshProUGUI _levelGridSizeText;
    [SerializeField] private TextMeshProUGUI _highScoreText; 
    [SerializeField] private Button _button;

    private int _levelIndex;
    private GameManager _gameManager;

    public void Initialize(int index, int rows, int columns, string levelName, bool isUnlocked, int highScore) {
        _levelIndex = index;
        _levelNameText.text = levelName;
        _levelGridSizeText.text = $"{rows}x{columns}";
        _button.interactable = isUnlocked;

        if(_highScoreText != null) {
            _highScoreText.gameObject.SetActive(isUnlocked);
            // Display the high score if it's greater than 0, otherwise show '-'
            if(highScore > 0) {
                _highScoreText.SetText($"Best: {0}", highScore);
            } else {
                _highScoreText.SetText("Best: -");
            }
        }

        if(!isUnlocked) {
            // Apply visual styling for locked state
            _levelNameText.alpha = 0.5f;
            _levelGridSizeText.alpha = 0.5f;
            if(_highScoreText != null) _highScoreText.alpha = 0.5f;
            _button.image.color = new Color(0.2f, 0.2f, 0.2f, 0.5f); // Made color slightly transparent
        } else {
            _levelNameText.alpha = 1f;
            _levelGridSizeText.alpha = 1f;
            if(_highScoreText != null) _highScoreText.alpha = 1f;
            _button.image.color = Color.white;
        }

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(OnLevelSelected);
    }

    private void OnLevelSelected() {
        Services.Get<GameManager>().StartLevel(_levelIndex);
    }
}