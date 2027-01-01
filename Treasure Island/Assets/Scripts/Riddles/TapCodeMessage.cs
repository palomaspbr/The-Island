using UnityEngine;

/// <summary>
/// A word in tap code, in both languages. Each letter is two numbers: how many taps on the first wall (row)
/// and how many on the second (column), in a 5x5 alphabet where C and K share a place.
/// </summary>
[CreateAssetMenu(menuName = "The Island/Tap Code Message")]
public class TapCodeMessage : ScriptableObject
{
    [Tooltip("Row, column, row, column...")]
    [SerializeField] private int[] portugueseTaps;
    [Tooltip("Row, column, row, column...")]
    [SerializeField] private int[] englishTaps;

    public int[] Current => GameLanguage.Choose(portugueseTaps, englishTaps);
}
