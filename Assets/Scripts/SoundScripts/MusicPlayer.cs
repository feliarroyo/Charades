using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This class manages music to be played 
/// </summary>
public class MusicPlayer : MonoBehaviour
{
    public AudioClip clip;

    void Start()
    {
        if (AudioSources.Music.clip != clip)
        {
            PlayTrack();
            AudioSources.Music.Play();
        }
    }
    
    /// <summary>
    /// Sets up the player's track in the Music's Audio Source.
    /// </summary>
    public void PlayTrack(){
        AudioSources.Music.clip = this.clip;
    }

    /// <summary>
    /// Stops the music track currently playing.
    /// </summary>
    public static void StopMusic(){
        AudioSources.Music.Stop();
    }
}