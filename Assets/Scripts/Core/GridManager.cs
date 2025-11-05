using UnityEngine;

/// <summary>
/// Handles generation and layout of the card grid.
/// </summary>
public class GridManager : MonoBehaviour {
    void Awake() {
        Services.Register(this);
    }
}