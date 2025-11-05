using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private TextMeshProUGUI _levelGridSizeText;
    [SerializeField] private Button _button;

    private int _levelIndex;
    private GameManager _gameManager;

    public void Initialize(int index, int rows, int columns, string levelName, bool isUnlocked) {
        _levelIndex = index;
        _levelNameText.text = levelName;
        _levelGridSizeText.text = $"{rows}x{columns}";
        _button.interactable = isUnlocked;

        if(!isUnlocked) {
            _levelNameText.alpha = 0.5f;
            _levelGridSizeText.alpha = 0.5f;
            _button.image.color = new Color(0.2f, 0.2f, 0.2f);
        }

        _button.onClick.AddListener(OnLevelSelected);
    }

    private void OnLevelSelected() {
        Services.Get<GameManager>().StartLevel(_levelIndex);
    }
}