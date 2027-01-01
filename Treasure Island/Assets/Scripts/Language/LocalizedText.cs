using UnityEngine;

/// <summary>One text of the game in both languages. Create with: Create > The Island > Localized Text.</summary>
[CreateAssetMenu(menuName = "The Island/Localized Text")]
public class LocalizedText : ScriptableObject
{
    [TextArea] [SerializeField] private string portuguese;
    [TextArea] [SerializeField] private string english;

    public string Current => GameLanguage.Choose(portuguese, english);
}
