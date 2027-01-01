using System;
using UnityEngine;

/// <summary>Keeps the volumes chosen in the menus (0 to 1), and tells everyone when one changes.</summary>
public static class GameVolume
{
    // The music starts in the middle, so the player can also make it louder.
    private const float DefaultMusic = 0.5f;
    private const float DefaultEffects = 1f;

    public static event Action Changed;

    public static float Get(VolumeKind kind)
    {
        return PlayerPrefs.GetFloat(SaveKey(kind), kind == VolumeKind.Music ? DefaultMusic : DefaultEffects);
    }

    public static void Set(VolumeKind kind, float volume)
    {
        PlayerPrefs.SetFloat(SaveKey(kind), Mathf.Clamp01(volume));
        PlayerPrefs.Save();
        Changed?.Invoke();
    }

    private static string SaveKey(VolumeKind kind)
    {
        return "volume " + kind;
    }
}
