using UnityEngine;

/// <summary>The reset button of level 2: starts the taps again when Shu steps on it.</summary>
public class ResetTapsButton : MonoBehaviour
{
    [SerializeField] private TapCodeGame tapCode;
    [SerializeField] private GameObject pressedImage;
    [SerializeField] private SoundEffect sound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        tapCode.StartOver();
        pressedImage.SetActive(true);
        sound.Play();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) pressedImage.SetActive(false);
    }
}
