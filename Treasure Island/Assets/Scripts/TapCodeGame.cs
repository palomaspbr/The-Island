using UnityEngine;

/// <summary>
/// Level 2: each bump on the right wall is one tap of the message. Wall 1 taps the rows and wall 2 the columns,
/// so Shu has to change walls every time the current one goes silent.
/// </summary>
public class TapCodeGame : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clip;
    [Tooltip("The word to tap (Assets/Data/Riddles).")]
    [SerializeField] private TapCodeMessage message;

    private int group;
    private int tapsInGroup;

    private void OnEnable()
    {
        GameLanguage.Changed += StartOver;
    }

    private void OnDisable()
    {
        GameLanguage.Changed -= StartOver;
    }

    /// <summary>Returns true when the bump made a tap.</summary>
    public bool Bump(int wall)
    {
        int[] taps = message.Current;
        if (group >= taps.Length || wall != WallOf(group)) return false;

        audioSource.PlayOneShot(clip);
        tapsInGroup++;
        if (tapsInGroup == taps[group])
        {
            group++;
            tapsInGroup = 0;
        }
        return true;
    }

    private static int WallOf(int group)
    {
        return group % 2 == 0 ? 1 : 2;
    }

    /// <summary>Goes back to the first tap of the message.</summary>
    public void StartOver()
    {
        group = 0;
        tapsInGroup = 0;
    }
}
