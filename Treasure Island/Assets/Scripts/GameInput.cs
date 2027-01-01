using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Tells whether the keyboard and mouse belong to the game now, or to a menu or the answer box.</summary>
public static class GameInput
{
    public static bool IsPaused => Time.timeScale == 0f;

    /// <summary>False while paused or typing: answers contain A, S, D and Z, which also move and spin Shu.</summary>
    public static bool KeysControlShu => !IsPaused && !IsTyping();

    private static bool IsTyping()
    {
        EventSystem events = EventSystem.current;
        if (events == null || events.currentSelectedGameObject == null) return false;
        return events.currentSelectedGameObject.TryGetComponent(out TMP_InputField field) && field.isFocused;
    }
}
