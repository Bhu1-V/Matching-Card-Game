using UnityEngine;

/// <summary>
/// Manages the playback of game audio and sound effects.
/// </summary>
public class SoundManager : MonoBehaviour {
    void Awake() {
        Services.Register(this);
    }
}