using UnityEngine;

public static class GameModeManager
{
    public static bool IsMultiplayer = false;

    public static void StartSingleplayer()
    {
        IsMultiplayer = false;
    }

    public static void StartMultiplayer()
    {
        IsMultiplayer = true;
    }
}

