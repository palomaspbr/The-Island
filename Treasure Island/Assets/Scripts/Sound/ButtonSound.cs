using UnityEngine;

/// <summary>Plays a sound when its menu button is pressed with the mouse or the keyboard.</summary>
[RequireComponent(typeof(UnityEngine.UI.Button))]
public class ButtonSound : MonoBehaviour
{
    [SerializeField] private SoundEffect sound;

    private void Awake()
    {
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(sound.Play);
    }
}
