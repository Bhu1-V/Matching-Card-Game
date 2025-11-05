using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CardDataProcessor : EditorWindow {

    private const string SPRITE_SOURCE_PATH = "Assets/Sprites/Cards";
    private const string CARD_DATA_TARGET_PATH = "Assets/ScriptableObjects/Data/Cards Data";
    private const string BACK_CARD_NAME = "backCard";

    [MenuItem("Tools/Card Match/Process Card Sprites")]
    public static void ShowWindow() {
        GetWindow<CardDataProcessor>("Card Processor");
    }

    void OnGUI() {
        GUILayout.Label("Card Data Processor", EditorStyles.boldLabel);
        GUILayout.Space(10);
        EditorGUILayout.HelpBox($"This tool will find all sprites in:\n{SPRITE_SOURCE_PATH}\n\nIt will then create or update corresponding CardData ScriptableObjects in:\n{CARD_DATA_TARGET_PATH}", MessageType.Info);
        GUILayout.Space(10);

        if(GUILayout.Button("Process Sprites", GUILayout.Height(40))) {
            ProcessSprites();
        }
    }

    private void ProcessSprites() {
        // Ensure the target directory exists
        Directory.CreateDirectory(CARD_DATA_TARGET_PATH);

        // 1. Load all existing CardData assets from the target path
        Dictionary<string, CardData> existingAssets = LoadExistingAssets();

        // 2. Find the highest current CardID
        int maxCardID = 0;
        if(existingAssets.Count > 0) {
            maxCardID = existingAssets.Values.Max(card => card.CardID);
        }

        // 3. Find all sprites in the source path
        string[] spriteGuids = AssetDatabase.FindAssets("t:Sprite", new[] { SPRITE_SOURCE_PATH });

        int createdCount = 0;
        int updatedCount = 0;

        try {
            AssetDatabase.StartAssetEditing(); // Optimize by batching

            foreach(string guid in spriteGuids) {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

                if(sprite == null) continue;
                if(sprite.name == BACK_CARD_NAME) continue;

                string assetName = sprite.name;
                string assetPath = Path.Combine(CARD_DATA_TARGET_PATH, $"{assetName}.asset");

                // Check if an asset with this name already exists
                if(existingAssets.TryGetValue(assetName, out CardData cardData)) {
                    // EXISTS: Update existing asset
                    if(cardData.CardFaceSprite != sprite) {
                        cardData.CardFaceSprite = sprite;
                        EditorUtility.SetDirty(cardData);
                        updatedCount++;
                    }
                } else {
                    // DOES NOT EXIST: Create new asset
                    CardData newCardData = ScriptableObject.CreateInstance<CardData>();

                    maxCardID++;
                    newCardData.CardID = maxCardID;
                    newCardData.CardFaceSprite = sprite;

                    AssetDatabase.CreateAsset(newCardData, assetPath);
                    createdCount++;
                }
            }
        } finally {
            AssetDatabase.StopAssetEditing(); // Stop batching and save
            AssetDatabase.SaveAssets();
        }

        AssetDatabase.Refresh();

        string summary = $"Processing Complete!\n\nCreated: {createdCount}\nUpdated: {updatedCount}";
        Debug.Log(summary);
        EditorUtility.DisplayDialog("Card Processor", summary, "OK");
    }

    private Dictionary<string, CardData> LoadExistingAssets() {
        Dictionary<string, CardData> assets = new Dictionary<string, CardData>();
        string[] guids = AssetDatabase.FindAssets("t:CardData", new[] { CARD_DATA_TARGET_PATH });

        foreach(string guid in guids) {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            CardData cardData = AssetDatabase.LoadAssetAtPath<CardData>(path);
            if(cardData != null && !assets.ContainsKey(cardData.name)) {
                assets.Add(cardData.name, cardData);
            }
        }
        return assets;
    }
}