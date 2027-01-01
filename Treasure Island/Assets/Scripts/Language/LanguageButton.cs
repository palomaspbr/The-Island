using UnityEngine;

/// <summary>Switches between Portuguese and English. Call Toggle from a button's On Click.</summary>
public class LanguageButton : MonoBehaviour
{
    public void Toggle()
    {
        GameLanguage.Toggle();
    }
}
