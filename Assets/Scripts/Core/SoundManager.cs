using UnityEngine;

/// <summary>
/// Manages the playback of game audio and sound effects.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour {

    public enum SoundType { FLIP, MATCH, MISMATCH, GAMEOVER }

    [SerializeField] private AudioClip _flipClip;
    [SerializeField] private AudioClip _matchClip;
    [SerializeField] private AudioClip _mismatchClip;
    [SerializeField] private AudioClip _gameOverClip;

    private AudioSource _sfxSource;

    void Awake() {
        Services.Register(this);
        _sfxSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Plays a specified sound effect one time.
    /// </summary>
    public void PlaySound(SoundType type) {
        switch(type) {
            case SoundType.FLIP:
                _sfxSource.PlayOneShot(_flipClip);
                break;
            case SoundType.MATCH:
                _sfxSource.PlayOneShot(_matchClip);
                break;
            case SoundType.MISMATCH:
                _sfxSource.PlayOneShot(_mismatchClip);
                break;
            case SoundType.GAMEOVER:
                _sfxSource.PlayOneShot(_gameOverClip);
                break;
        }
    }
}