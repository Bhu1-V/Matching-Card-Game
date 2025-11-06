using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CircularTimer : MonoBehaviour {

    [Tooltip("The Image component for the circular fill.")]
    [SerializeField] private Image _timerImage;

    private Coroutine _timerCoroutine;

    public bool IsRunning { get; private set; }

    void Awake() {
        if(_timerImage == null) {
            _timerImage = GetComponent<Image>();
        }
        StopTimer();
    }

    public void StartTimer(float duration) {
        if(duration <= 0) return;

        StopTimer();
        IsRunning = true;
        _timerCoroutine = StartCoroutine(TimerCoroutine(duration));
    }

    public void StopTimer() {
        if(_timerCoroutine != null) {
            StopCoroutine(_timerCoroutine);
            _timerCoroutine = null;
        }
        IsRunning = false;
        if(_timerImage != null) _timerImage.fillAmount = 0f;
    }

    private IEnumerator TimerCoroutine(float duration) {
        _timerImage.fillAmount = 1.0f;
        float elapsedTime = 0f;

        while(elapsedTime < duration) {
            float fill = 1.0f - (elapsedTime / duration);
            _timerImage.fillAmount = fill;

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        _timerImage.fillAmount = 0.0f;
        IsRunning = false;
        _timerCoroutine = null;
        gameObject.SetActive(false);
    }
}