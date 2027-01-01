using TMPro;
using UnityEngine;

/// <summary>Keeps the text of its object in the current language. Needs a TextMesh Pro text on the same object.</summary>
[RequireComponent(typeof(TMP_Text))]
public class LocalizedLabel : MonoBehaviour
{
    [Tooltip("The text asset with both languages (Assets/Data/Texts).")]
    [SerializeField] private LocalizedText text;

    private void OnEnable()
    {
        GameLanguage.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        GameLanguage.Changed -= Refresh;
    }

    private void Refresh()
    {
        GetComponent<TMP_Text>().text = text.Current;
    }
}
