using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<string> OnShowPopup;
    public static event Action<string> OnShowPopupLeaveMatch;

    public static void TriggerShowPopup(string message)
    {
        OnShowPopup?.Invoke(message);
    }

    public static void TriggerShowPopupLeaveMatch(string message)
    {
        OnShowPopupLeaveMatch?.Invoke(message);
    }
}
