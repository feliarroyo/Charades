using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CustomCategoryButtonLogic : MonoBehaviour
{
    public SoundEffectPlayer failSound;
    public static CategoryButton catToDelete;
    private static string pathToDelete; // stored on click, since the button is destroyed when the scene changes

    public void OnClick()
    {
        switch (CustomCategoryLoader.status)
        {
            case CustomCategoryLoader.Status.Delete:
                catToDelete = GetComponent<CategoryButton>();
                pathToDelete = catToDelete.customFilePath;
                GetComponent<SceneLoader>().LoadScene("DeleteCustom");
                break;
            case CustomCategoryLoader.Status.Export:
                ExportFiles();
                break;
            case CustomCategoryLoader.Status.Edit:
            default:
                GetComponent<SoundEffectPlayer>().PlayClip();
                GetComponent<CategoryButton>().SetCategoryAsEdit();
                GetComponent<TriggerMenuVariant>().SetCurrentEditMode();
                GetComponent<SceneLoader>().LoadScene("CustomCreator");
                break;
        }
    }

    public void ExportFiles()
    {
        string filePath = GetComponent<CategoryButton>().customFilePath;
    #if UNITY_STANDALONE_WIN || UNITY_EDITOR
        ShowCustomFolder(filePath);
    #endif
    #if UNITY_ANDROID
            CustomCategoryFiles.Share(filePath);
    #endif
    }

    // Used to delete a category's json file when it is removed.
    public void DeleteFile()
    {
        failSound.PlayClip();
        catToDelete.jsonCategoryName = null;
        catToDelete.RemoveCategory();
        File.Delete(pathToDelete);
        pathToDelete = null;
        GetComponent<SceneLoader>().LoadScene(Const.SCENE_CUSTOMSELECT);
    }

    public void ShowCustomFolder(string filePath)
    {
        filePath = filePath.Replace(@"/", @"\");   // explorer doesn't like front slashes
        System.Diagnostics.Process.Start("explorer.exe", "/select," + filePath);
    }
}