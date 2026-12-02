using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private static string lastScene = Const.SCENE_MAINMENU;
    private static bool isLoading = false;
    private bool preloadedSceneReady = false;

    public void LoadScene(string sceneName){
        if (isLoading)
            return;
        lastScene = SceneManager.GetActiveScene().name;
        StartCoroutine(LoadAsync(sceneName, () => true));
    }

    /// <summary>
    /// Loads the scene opened before the current one.
    /// </summary>
    public void LoadLastScene(){
        if (isLoading)
            return;
        string sceneName = lastScene;
        lastScene = SceneManager.GetActiveScene().name;
        StartCoroutine(LoadAsync(sceneName, () => true));
    }

    /// <summary>
    /// Starts loading a scene in the background, to be shown once <see cref="loadPreloaded"/> is called.
    /// </summary>
    public void PreloadScene(string sceneName){
        preloadedSceneReady = false;
        StartCoroutine(PreloadAsync(sceneName));
    }

    public void loadPreloaded(){
        preloadedSceneReady = true;
    }

    private IEnumerator PreloadAsync(string sceneName){
        yield return null;
        yield return LoadAsync(sceneName, () => preloadedSceneReady);
    }

    /// <summary>
    /// Loads a scene asynchronously, switching to it once loaded and allowed.
    /// </summary>
    /// <param name="mayActivate">Whether the loaded scene can be shown yet.</param>
    private static IEnumerator LoadAsync(string sceneName, Func<bool> mayActivate){
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;
        isLoading = true;
        while (!asyncLoad.isDone)
        {
            if (asyncLoad.progress >= 0.9f) // loaded, waiting for activation
            {
                isLoading = false;
                if (mayActivate())
                    asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    public static bool IsLoading(){
        return isLoading;
    }
    public void QuitGame(){
        if (Application.platform == RuntimePlatform.Android){
            AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call<bool>("moveTaskToBack", true);
        }
        else
            Application.Quit();
    }
}