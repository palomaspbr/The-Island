using System.Collections;
using UnityEngine;

/// <summary>Takes Shu to the final scene when they spin on the boat after solving the last riddle.</summary>
public class CheckBoatCollision : MonoBehaviour
{
    private const float SecondsBeforeLeaving = 1.5f;

    [SerializeField] private SoundEffect splashSound;

    private bool isShuOnBoat;
    private bool isLeaving;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isShuOnBoat = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) isShuOnBoat = false;
    }

    private void Update()
    {
        // Spinning means pressing Z many times: only the first one may start the trip.
        if (isLeaving || !isShuOnBoat || !GameProgress.CanLeaveIsland) return;

        if (GameInput.KeysControlShu && Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(WaitAndTransition());
        }
    }

    private IEnumerator WaitAndTransition()
    {
        isLeaving = true;
        GameProgress.CanLeaveIsland = false;
        splashSound.Play();
        yield return new WaitForSeconds(SecondsBeforeLeaving);
        LevelManager.Instance.LoadScene("8 - Final", "Fade");
    }
}
