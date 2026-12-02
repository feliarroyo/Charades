using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Config : MonoBehaviour
{
    public static bool customMenu = true;
    public static bool creatingNewCategory = true;
    
    // Start is called before the first frame update
    void Start()
    {
        MenuConfig();
        AudioSources.Music.volume = Settings.MusicVolume;
        AudioSources.SoundEffects.volume = Settings.SoundVolume;
        // This object persists between scenes (DontDestroy), so Start only runs on the first
        // main menu load: reapply menu settings whenever the main menu is loaded again
        // (e.g. when leaving a round from the pause menu).
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == Const.SCENE_MAINMENU)
            MenuConfig();
    }

    /// <summary>
    /// Sets settings for menu interaction (portrait display / allow sleep timeout / play music)
    /// </summary>
    public static void MenuConfig(){
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.sleepTimeout = SleepTimeout.SystemSetting;
        if (!AudioSources.Music.isPlaying)
            AudioSources.Music.Play();
    }
    
    /// <summary>
    /// Sets settings for gameplay (landscape display / no sleep timeout or music playing).
    /// Screen orientation is kept as is as long as it's in landscape display.
    /// </summary>
    public static void GameplayConfig(){
    // settings for gameplay (landscape / no sleep nor music)
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        AudioSources.Music.Stop();
        if (Screen.orientation == ScreenOrientation.LandscapeRight)
            Screen.orientation = ScreenOrientation.LandscapeRight;
        else
            Screen.orientation = ScreenOrientation.LandscapeLeft;
    }
}