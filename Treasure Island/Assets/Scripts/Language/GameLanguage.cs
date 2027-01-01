using System;
using UnityEngine;

/// <summary>Knows the chosen language, remembers it between sessions and tells everyone when it changes.</summary>
public static class GameLanguage
{
    private const string SaveKey = "language";

    public static event Action Changed;

    public static Language Current
    {
        get => (Language)PlayerPrefs.GetInt(SaveKey, (int)SystemDefault());
        set
        {
            if (value == Current) return;
            PlayerPrefs.SetInt(SaveKey, (int)value);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }

    /// <summary>Returns the option that belongs to the current language.</summary>
    public static T Choose<T>(T portuguese, T english)
    {
        return Current == Language.Portuguese ? portuguese : english;
    }

    public static void Toggle()
    {
        Current = Choose(Language.English, Language.Portuguese);
    }

    private static Language SystemDefault()
    {
        return Application.systemLanguage == SystemLanguage.Portuguese ? Language.Portuguese : Language.English;
    }
}
