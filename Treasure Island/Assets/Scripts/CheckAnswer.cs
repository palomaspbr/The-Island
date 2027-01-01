using TMPro;
using UnityEngine;

/// <summary>Opens the next level when the right answer is typed. Call Answer from the input field's On End Edit.</summary>
public class CheckAnswer : MonoBehaviour
{
    [Tooltip("The answers of this level (Assets/Data/Riddles).")]
    [SerializeField] private Riddle riddle;
    public TMP_InputField input;
    public string nextScene;

    public void Answer()
    {
        if (riddle.IsCorrect(input.text))
            LevelManager.Instance.LoadScene(nextScene, "Fade");
    }
}
