using System.Collections;
using UnityEngine;

/// <summary>The barrel that hides the way to the levels. It stays open for the rest of the game.</summary>
public class SingleBarrel : MonoBehaviour
{
    private const float SecondsBeforeOpening = .7f;

    private AudioSource audioSource;
    public AudioClip clip;
    public GameObject text;
    public GameObject levelMoveForward;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (GameProgress.BarrelOpened) Open();
    }

    void OnMouseDown()
    {
        // This also fires when the click was on the pause menu in front of the barrel.
        if (GameInput.IsPaused) return;

        audioSource.PlayOneShot(clip);
        StartCoroutine(Wait());
    }

    IEnumerator Wait()
    {
        GetComponent<Collider2D>().enabled = false;
        yield return new WaitForSeconds(SecondsBeforeOpening);
        GameProgress.BarrelOpened = true;
        Open();
    }

    private void Open()
    {
        text.SetActive(false);
        levelMoveForward.SetActive(true);
        gameObject.SetActive(false);
    }
}
