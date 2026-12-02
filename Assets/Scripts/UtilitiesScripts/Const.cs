using UnityEngine;
using UnityEngine.Localization.Settings;

/// <summary>
/// This class contains constants used through the entire code.
/// </summary>
public static class Const
{
    public enum GameModes
    {
        QuickPlay,
        Competition,
        MashUp
    };
    // Mash-Up category values
    public const string MASHUP_NAME = "Mash-Up";
    public const string MASHUP_ICON = "pregunta";
    public const string DEFAULT_ICON = "default";
    // Scenes
    public const string SCENE_MAINMENU = "MainMenu";
    public const string SCENE_PRESENT = "Presentation";
    public const string SCENE_CATSELECT = "CategorySelection";
    public const string SCENE_CUSTOMSELECT = "CustomSelection";
    public const string SCENE_CHARADES = "Round";
    public const string SCENE_ROUNDRESULTS = "RoundResults";
    public const string SCENE_FINALRESULTS = "FinalResults";
    public const string SCENE_CUSTOMCREATOR = "CustomCreator";
    public const string SCENE_DELETECUSTOM = "DeleteCustom";
    public static string customDirectory = Application.persistentDataPath + "/customCategories";
    public static Color DefaultBGColor = new(0.1921569f, 0.3019608f, 0.4745098f, 1f);
    public static Color CorrectTextColor = new(1f, 0.7333333f, 0f, 1f);
    public static Color TeamsEnabledTextColor = new(0.67f, 0.286f, 0.023f, 1f);
    public static Color TeamsDisabledTextColor = new(0.4f, 0.4f, 0.4f, 1f);

    /// <summary>
    /// Whether the game is in English. Only used to pick data files; texts come from the string table (see <see cref="Strings"/>).
    /// </summary>
    public static bool EnglishLocaleActive()
    {
        return LocalizationSettings.SelectedLocale != null && LocalizationSettings.SelectedLocale.Identifier.Code == "en";
    }
}