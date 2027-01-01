using UnityEngine;

/// <summary>What the player has done so far, kept between scenes and sessions.</summary>
public static class GameProgress
{
    private const string BarrelKey = "barrel";
    private const string CanLeaveKey = "canWin";

    public static bool BarrelOpened
    {
        get => PlayerPrefs.GetInt(BarrelKey) == 1;
        set => PlayerPrefs.SetInt(BarrelKey, value ? 1 : 0);
    }

    /// <summary>True once the last riddle is solved: the boat then takes Shu away.</summary>
    public static bool CanLeaveIsland
    {
        get => PlayerPrefs.GetInt(CanLeaveKey) == 1;
        set => PlayerPrefs.SetInt(CanLeaveKey, value ? 1 : 0);
    }

    public static void Reset()
    {
        BarrelOpened = false;
        CanLeaveIsland = false;
    }
}
