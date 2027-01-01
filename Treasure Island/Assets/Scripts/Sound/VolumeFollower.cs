using UnityEngine;

/// <summary>
/// Makes its AudioSource follow a volume of the menus. The volume set in the AudioSource is the loudest it gets.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class VolumeFollower : MonoBehaviour
{
    [SerializeField] private VolumeKind kind;

    private AudioSource audioSource;
    private float loudest;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        loudest = audioSource.volume;
    }

    private void OnEnable()
    {
        GameVolume.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        GameVolume.Changed -= Refresh;
    }

    private void Refresh()
    {
        audioSource.volume = loudest * GameVolume.Get(kind);
    }
}
