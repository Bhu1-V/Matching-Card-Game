using UnityEngine;

/// <summary>
/// ScriptableObject defining static data for a single card type.
/// </summary>
[CreateAssetMenu(fileName = "CardData_New", menuName = "Card-Match/Card Data")]
public class CardData : ScriptableObject {
    [Tooltip("The integer ID used for matching")]
    public int CardID;

    [Tooltip("The sprite for the card's face")]
    public Sprite CardFaceSprite;

    [Tooltip("The ASCII character for card's face (if CardFaceSprite is Null)")]
    public char CardFaceCharacter;
}