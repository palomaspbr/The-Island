using TMPro;
using UnityEngine;

/// <summary>Opens the next level when the right answer is typed. Call Answer from the input field's On End Edit.</summary>
public class CheckAnswer : MonoBehaviour
{
    [Tooltip("The answers of this level (Assets/Data/Riddles).")]
    [SerializeField] private Riddle riddle;
    public TMP_InputField input;
    public string nextScene;
    [SerializeField] private SoundEffect rightSound;
    [SerializeField] private SoundEffect wrongSound;

    public void Answer()
    {
        // Leaving the box empty is not an answer.
        if (string.IsNullOrWhiteSpace(input.text)) return;

        if (!riddle.IsCorrect(input.text))
        {
            wrongSound.Play();
            return;
        }

        rightSound.Play();
        LevelManager.Instance.LoadScene(nextScene, "Fade");
    }
}
