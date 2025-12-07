using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;

public static class LocalizationHelper
{
    public static string LocalizePopUp(string key)
    {
        var table = LocalizationSettings.StringDatabase.GetTable("PopUp");
        if (table == null)
        {
            Debug.LogError("String Table not found!");
            return key;
        }

        return table.GetEntry(key).GetLocalizedString();
    }
}
