using System.Collections;
using UnityEngine;

/// <summary>The button of level 1: plays a Morse message, in the current language, when Shu steps on it.</summary>
public class Button : MonoBehaviour
{
    private AudioSource _audioSource;
    [Tooltip("The message in Portuguese.")]
    [SerializeField] private AudioClip _audioClip;
    [Tooltip("The message in English.")]
    [SerializeField] private AudioClip _audioClipEnglish;
    [SerializeField] private GameObject _buttonPressed;

    private bool _isPlaying;

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Two messages at the same time can't be understood.
        if (_isPlaying || !other.CompareTag("Player")) return;

        StartCoroutine(PlayMessage(GameLanguage.Choose(_audioClip, _audioClipEnglish)));
    }

    IEnumerator PlayMessage(AudioClip message)
    {
        _isPlaying = true;
        _buttonPressed.SetActive(true);
        _audioSource.PlayOneShot(message);
        yield return new WaitForSeconds(message.length);
        _buttonPressed.SetActive(false);
        _isPlaying = false;
    }
}
