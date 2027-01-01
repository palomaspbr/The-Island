using UnityEngine;

/// <summary>A sound and how loud it is. To change a sound of the game, change its asset in Data/Sounds.</summary>
[CreateAssetMenu(menuName = "The Island/Sound Effect")]
public class SoundEffect : ScriptableObject
{
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 0.5f;

    public void Play()
    {
        if (SoundPlayer.Instance != null) SoundPlayer.Instance.Play(this);
    }
}
