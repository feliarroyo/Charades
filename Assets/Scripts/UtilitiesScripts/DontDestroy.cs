using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Class used to avoid destroying GameObjects between scenes.
/// </summary>
public class DontDestroy : MonoBehaviour
{
    public static HashSet<string> instances = new();
    
    // Awake runs before any Start, so a duplicate is gone before other scripts look for these objects.
    void Awake()
    {
        string instance = gameObject.name;
        if (instances.Contains(instance)){
            // Destroy only takes effect at the end of the frame; deactivating right away
            // keeps GameObject.Find and other scripts from using the duplicate meanwhile.
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }
        instances.Add(instance);
        DontDestroyOnLoad(gameObject);
    }

}
