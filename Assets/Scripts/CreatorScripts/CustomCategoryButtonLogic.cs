using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CustomCategoryButtonLogic : MonoBehaviour
{
    public SoundEffectPlayer failSound;
    public static CategoryButton catToDelete;
    private static string pathToDelete; // stored on click, since the button is destroyed when the scene changes
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnClick()
    {
        switch (CustomCategoryLoader.status)
        {
            case CustomCategoryLoader.Status.Delete:
                catToDelete = GetComponent<CategoryButton>();
                pathToDelete = GetCategoryFilePath(catToDelete);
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
        string filePath = GetCategoryFilePath(GetComponent<CategoryButton>());
    #if UNITY_STANDALONE_WIN || UNITY_EDITOR
        ShowCustomFolder(filePath);
    #endif
    #if UNITY_ANDROID
            //NativeFilePicker.Permission permission = NativeFilePicker.ExportFile( filePath, ( success ) => Debug.Log( "File exported: " + success ) );
            new NativeShare().AddFile(filePath).SetSubject("Charadas - Categoría personalizada").SetText("Puedes agregar la categoría a Charadas en la sección de Crear categorías, pulsando el botón de Importar categoría y seleccionando el archivo.").Share();
    #endif
    }

    // Used to delete a category's json file when it is removed.
    public void DeleteFile()
    {
        failSound.PlayClip();
        string filePath = pathToDelete ?? GetCategoryFilePath(catToDelete);
        catToDelete.jsonCategoryName = null;
        catToDelete.RemoveCategory();
        File.Delete(filePath);
        pathToDelete = null;
        GetComponent<SceneLoader>().LoadScene(Const.SCENE_CUSTOMSELECT);
    }

    /// <summary>
    /// Returns the path of the file the category button was loaded from. Imported files can have
    /// a name that does not match the category title, so the title is only used as a fallback.
    /// </summary>
    private static string GetCategoryFilePath(CategoryButton button)
    {
        if (!string.IsNullOrEmpty(button.customFilePath))
            return button.customFilePath;
        return Path.Combine(Const.customDirectory, button.GetFileName() + ".json");
    }

    public void ShowCustomFolder(string filePath)
    {
        filePath = filePath.Replace(@"/", @"\");   // explorer doesn't like front slashes
        System.Diagnostics.Process.Start("explorer.exe", "/select," + filePath);
    }
}