using Unity.VisualScripting;
using UnityEngine;

public class AlarmSystem : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _alarmClip;
    [SerializeField] private float _fadeSpeed = 0.5f;

    private float _currentVolume = 0f;
    private float _targetVolume = 0f;
    private bool _isScammerInside = false;

    private void Awake()
    {
        _audioSource.clip = _alarmClip;
        _audioSource.loop = true;
        _audioSource.volume = 0f;
        _audioSource.Play();
    }

    private void Update()
    {
        if (_isScammerInside == true)
            _targetVolume= 1f;
        else
            _targetVolume = 0f;

        _currentVolume = Mathf.MoveTowards(_currentVolume, _targetVolume, _fadeSpeed * Time.deltaTime);

        _audioSource.volume = _currentVolume;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.TryGetComponent(out Scammer scammer))
            _isScammerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.TryGetComponent(out Scammer scammer))
            _isScammerInside = false;
    }
}