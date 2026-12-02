using UnityEngine;

/// <summary>
/// Behavior of the custom category buttons in the Category Creator menu, depending on the menu's mode.
/// </summary>
public class CustomCategoryButtonLogic : MonoBehaviour
{
    public SoundEffectPlayer failSound;
    // Stored on click, since the button is destroyed when the delete confirmation scene loads.
    private static Category categoryToDelete;
    private static string pathToDelete;

    public void OnClick()
    {
        CategoryButton button = GetComponent<CategoryButton>();
        switch (CustomCategoryLoader.status)
        {
            case CustomCategoryLoader.Status.Delete:
                categoryToDelete = button.Category;
                pathToDelete = button.CustomFilePath;
                GetComponent<SceneLoader>().LoadScene(Const.SCENE_DELETECUSTOM);
                break;
            case CustomCategoryLoader.Status.Export:
                ExportFile(button.CustomFilePath);
                break;
            case CustomCategoryLoader.Status.Edit:
            default:
                GetComponent<SoundEffectPlayer>().PlayClip();
                button.SetCategoryAsEdit();
                GetComponent<TriggerMenuVariant>().SetCurrentEditMode();
                GetComponent<SceneLoader>().LoadScene(Const.SCENE_CUSTOMCREATOR);
                break;
        }
    }

    private static void ExportFile(string filePath)
    {
    #if UNITY_STANDALONE_WIN || UNITY_EDITOR
        CustomCategoryFiles.ShowInExplorer(filePath);
    #endif
    #if UNITY_ANDROID
        CustomCategoryFiles.Share(filePath);
    #endif
    }

    /// <summary>
    /// Deletes the category chosen for deletion, once confirmed.
    /// </summary>
    public void DeleteFile()
    {
        failSound.PlayClip();
        CustomCategoryFiles.Delete(categoryToDelete, pathToDelete);
        categoryToDelete = null;
        pathToDelete = null;
        GetComponent<SceneLoader>().LoadScene(Const.SCENE_CUSTOMSELECT);
    }
}
