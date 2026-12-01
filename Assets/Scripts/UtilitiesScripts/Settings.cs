using UnityEngine;

/// <summary>
/// Player settings saved between sessions. Each setting's key and default value are defined only here.
/// </summary>
public static class Settings
{
    private const string
        KEY_SHOWSCREENBUTTONS = "showScreenButtons",
        KEY_USEMOTIONCONTROLS = "useMotionControls",
        KEY_MUSICVOLUME = "musicVolume",
        KEY_SOUNDVOLUME = "soundVolume",
        KEY_ROUNDDURATION = "roundDuration",
        KEY_WAITDURATION = "answerWaitDuration",
        KEY_MASHUPROUNDCOUNT = "mashupRoundCount",
        KEY_TEAMCOUNT = "teams",
        KEY_TEAMNAME_PREFIX = "Team", // followed by the team number, starting at 1
        KEY_LOCALE = "LocaleKey";

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat(KEY_MUSICVOLUME, 0.5f);
        set { PlayerPrefs.SetFloat(KEY_MUSICVOLUME, value); AudioSources.Music.volume = value; }
    }

    public static float SoundVolume
    {
        get => PlayerPrefs.GetFloat(KEY_SOUNDVOLUME, 0.5f);
        set { PlayerPrefs.SetFloat(KEY_SOUNDVOLUME, value); AudioSources.SoundEffects.volume = value; }
    }

    /// <summary>
    /// Length of a round, in seconds.
    /// </summary>
    public static int RoundDuration
    {
        get => PlayerPrefs.GetInt(KEY_ROUNDDURATION, 60);
        set => PlayerPrefs.SetInt(KEY_ROUNDDURATION, value);
    }

    /// <summary>
    /// Time the result of an answer stays on screen before the next prompt, in seconds.
    /// </summary>
    public static float AnswerWaitDuration
    {
        get => PlayerPrefs.GetFloat(KEY_WAITDURATION, 1f);
        set => PlayerPrefs.SetFloat(KEY_WAITDURATION, value);
    }

    public static int MashUpRoundCount
    {
        get => PlayerPrefs.GetInt(KEY_MASHUPROUNDCOUNT, 1);
        set => PlayerPrefs.SetInt(KEY_MASHUPROUNDCOUNT, value);
    }

    public static bool ShowScreenButtons
    {
        get => PlayerPrefs.GetInt(KEY_SHOWSCREENBUTTONS, 1) == 1;
        set => PlayerPrefs.SetInt(KEY_SHOWSCREENBUTTONS, value ? 1 : 0);
    }

    public static bool UseMotionControls
    {
        get => PlayerPrefs.GetInt(KEY_USEMOTIONCONTROLS, 1) == 1;
        set => PlayerPrefs.SetInt(KEY_USEMOTIONCONTROLS, value ? 1 : 0);
    }

    public static int TeamCount
    {
        get => PlayerPrefs.GetInt(KEY_TEAMCOUNT, 1);
        set => PlayerPrefs.SetInt(KEY_TEAMCOUNT, value);
    }

    public static bool TeamsEnabled => TeamCount > 1;

    /// <summary>
    /// Index of the selected locale within the available locales.
    /// </summary>
    public static int LocaleIndex
    {
        get => PlayerPrefs.GetInt(KEY_LOCALE, 0);
        set => PlayerPrefs.SetInt(KEY_LOCALE, value);
    }

    /// <param name="team">Team index, starting at 0.</param>
    /// <returns>Name the player gave to the team, or an empty string if none.</returns>
    public static string GetTeamName(int team)
    {
        return PlayerPrefs.GetString(KEY_TEAMNAME_PREFIX + (team + 1), "");
    }

    /// <param name="team">Team index, starting at 0.</param>
    public static void SetTeamName(int team, string name)
    {
        PlayerPrefs.SetString(KEY_TEAMNAME_PREFIX + (team + 1), name);
    }
}
