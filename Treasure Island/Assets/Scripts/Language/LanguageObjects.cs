using UnityEngine;

/// <summary>Shows one object in Portuguese and another in English, for riddles that are drawn in the scene.</summary>
public class LanguageObjects : MonoBehaviour
{
    [SerializeField] private GameObject portuguese;
    [SerializeField] private GameObject english;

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
        portuguese.SetActive(GameLanguage.Current == Language.Portuguese);
        english.SetActive(GameLanguage.Current == Language.English);
    }
}
