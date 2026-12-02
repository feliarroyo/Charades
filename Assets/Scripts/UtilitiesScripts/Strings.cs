using UnityEngine.Localization.Settings;

/// <summary>
/// Reads texts from the game's string table, in the language currently selected.
/// </summary>
public static class Strings
{
    private const string TABLE = "String Table Collection";

    /// <param name="key">Key of the entry in the string table.</param>
    /// <param name="arguments">Values for the entry's {0}, {1}... placeholders.</param>
    public static string Get(string key, params object[] arguments)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(TABLE, key, arguments);
    }
}
