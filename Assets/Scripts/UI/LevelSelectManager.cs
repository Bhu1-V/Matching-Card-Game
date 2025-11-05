using UnityEngine;
using System.Collections.Generic;

public class LevelSelectManager : MonoBehaviour {
    [Tooltip("The ScriptableObject containing all level definitions")]
    [SerializeField] private LevelDatabaseSO _levelDatabase;

    [Tooltip("The prefab for the level button UI element")]
    [SerializeField] private LevelButton _levelButtonPrefab;

    [Tooltip("The parent transform (Content area of the ScrollView)")]
    [SerializeField] private Transform _buttonContainer;

    [Header("TESTING")]
    [Tooltip("If true, all levels after the first one will appear locked, regardless of save data.")]
    [SerializeField] private bool _test_lockAllLevels = false;

    [Tooltip("If true, all levels appear unlocked, regardless of save data.")]
    [SerializeField] private bool _test_unlockAllLevels = false;
    

    private List<LevelButton> _activeButtons = new List<LevelButton>();

    void OnEnable() {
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

            // --- Determine Lock State ---
            bool isUnlocked = displayedLevelIndex <= unlockedIndex;
            if(_test_lockAllLevels && displayedLevelIndex > 0) isUnlocked = false;
            if(_test_unlockAllLevels) isUnlocked = true;

            // --- Retrieve High Score ---
            string levelID = level.LevelName;
            int highScore = persistence.GetHighScore(levelID);

            // --- Initialize Button ---
            newButton.Initialize(
                displayedLevelIndex,
                level.Rows,
                level.Columns,
                level.LevelName,
                isUnlocked,
                highScore
            );
            _activeButtons.Add(newButton);

            displayedLevelIndex++;
        }
    }
}