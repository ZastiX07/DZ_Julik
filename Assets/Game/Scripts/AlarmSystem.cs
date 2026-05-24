using System.Collections;
using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    [SerializeField] private AlarmTrigger _alarmTrigger;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _alarmClip;
    [SerializeField] private float _fadeSpeed = 0.5f;

    private float _currentVolume = 0f;
    private float _targetVolume = 0f;
    private bool _isScammerInside = false;

    private Coroutine _fadeCoroutine;

    private void Awake()
    {
        _audioSource.clip = _alarmClip;
        _audioSource.loop = true;
        _audioSource.volume = 0f;
        _audioSource.Play();
    }

    private void OnEnable()
    {
        _alarmTrigger.OnScammerInside += ChangeVolume;
    }

    private void OnDisable()
    {
        _alarmTrigger.OnScammerInside -= ChangeVolume;
    }

    private void ChangeVolume(bool isScammerInside)
    {
        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        float targetVolume = isScammerInside ? 1f : 0f;
        _fadeCoroutine = StartCoroutine(FadeVolume(targetVolume));
    }

    private IEnumerator FadeVolume(float targetVolume)
    {
        float startVolume = _audioSource.volume;
        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime * _fadeSpeed;

            _audioSource.volume = Mathf.Lerp(startVolume, targetVolume, time);

            yield return null;
        }

        _audioSource.volume = targetVolume;
        _fadeCoroutine = null;
    }
}