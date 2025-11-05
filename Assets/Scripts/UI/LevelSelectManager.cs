using UnityEngine;
using System.Collections.Generic;

public class LevelSelectManager : MonoBehaviour {
    [Tooltip("The ScriptableObject containing all level definitions")]
    [SerializeField] private LevelDatabaseSO _levelDatabase;

    [Tooltip("The prefab for the level button UI element")]
    [SerializeField] private LevelButton _levelButtonPrefab;

    [Tooltip("The parent transform (Content area of the ScrollView)")]
    [SerializeField] private Transform _buttonContainer;

    private List<LevelButton> _activeButtons = new List<LevelButton>();

    void Start() {
        PopulateLevelButtons();
    }

    public void PopulateLevelButtons() {
        foreach(var button in _activeButtons) {
            Destroy(button.gameObject);
        }
        _activeButtons.Clear();

        PersistenceManager persistence = Services.Get<PersistenceManager>();
        int unlockedIndex = persistence.GetUnlockedLevelIndex();

        int displayedLevelIndex = 0;

        for(int i = 0; i < _levelDatabase.Levels.Count; i++) {
            LevelDefinition level = _levelDatabase.Levels[i];

            if(!level.IsValid) {
                Debug.LogWarning($"Skipping invalid level at index {i}: '{level.LevelName}'. Total cards is odd.");
                continue;
            }

            LevelButton newButton = Instantiate(_levelButtonPrefab, _buttonContainer);
            bool isUnlocked = displayedLevelIndex <= unlockedIndex;

            newButton.Initialize(displayedLevelIndex, level.Rows, level.Columns, level.LevelName, isUnlocked);
            _activeButtons.Add(newButton);

            displayedLevelIndex++;
        }
    }
}