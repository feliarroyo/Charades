using UnityEngine;

/// <summary>
/// Gives access to the persistent "Music" and "SoundEffects" audio sources without searching the scene every time.
/// </summary>
public static class AudioSources
{
    private static AudioSource music;
    private static AudioSource soundEffects;

    public static AudioSource Music => Get(ref music, "Music");
    public static AudioSource SoundEffects => Get(ref soundEffects, "SoundEffects");

    /// <summary>
    /// Returns the cached audio source, searching for it again if it hasn't been found yet or was destroyed.
    /// </summary>
    private static AudioSource Get(ref AudioSource cached, string objectName)
    {
        if (cached == null)
        {
            GameObject go = GameObject.Find(objectName);
            cached = go != null ? go.GetComponent<AudioSource>() : null;
        }
        return cached;
    }
}
