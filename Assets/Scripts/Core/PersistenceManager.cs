using UnityEngine;

/// <summary>
/// Manages saving and loading game data.
/// </summary>
public class PersistenceManager : MonoBehaviour {
    void Awake() {
        Services.Register(this);
    }
}