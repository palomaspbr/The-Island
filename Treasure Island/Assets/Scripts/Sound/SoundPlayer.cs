using UnityEngine;

/// <summary>Plays the sound effects. It is inside the LevelManager prefab and needs an AudioSource.</summary>
[RequireComponent(typeof(AudioSource))]
public class SoundPlayer : MonoBehaviour
{
    public static SoundPlayer Instance { get; private set; }

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();

        // It stays when the scene changes, or the click of Restart would be cut off.
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    public void Play(SoundEffect effect)
    {
        audioSource.PlayOneShot(effect.clip, effect.volume);
    }
}
