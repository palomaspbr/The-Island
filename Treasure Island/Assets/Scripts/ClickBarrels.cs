using UnityEngine;

/// <summary>A barrel of level 3: plays a sound and tells the manager its number.</summary>
public class ClickBarrels : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip clip;
    public int numero;
    public BarrelManager manager;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        // This also fires when the click was on the pause menu in front of the barrel.
        if (GameInput.IsPaused) return;

        audioSource.PlayOneShot(clip);
        manager.Click(numero);
    }
}
