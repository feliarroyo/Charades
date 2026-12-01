using UnityEngine;

/// <summary>
/// Loads category icons from Resources.
/// </summary>
public static class Icons
{
    /// <returns>The icon with the given name, or the default icon if there's none.</returns>
    public static Sprite Load(string iconName)
    {
        Sprite icon = Resources.Load<Sprite>(iconName);
        return icon != null ? icon : Resources.Load<Sprite>(Const.DEFAULT_ICON);
    }
}
