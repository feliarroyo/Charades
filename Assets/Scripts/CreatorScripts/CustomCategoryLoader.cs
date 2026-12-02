using UnityEngine;
using System.Collections;
using System.IO;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// This class loads custom categories detected in the category selection screen.
/// </summary>
public class CustomCategoryLoader : MonoBehaviour
{
    public enum Status
    {
        Edit,
        Export,
        Delete
    };
    public GameObject categoryButtonPrefab;
    public GameObject customParent;

    public static Status status;
    public TextMeshProUGUI exportButtonLabel;
    public TextMeshProUGUI importButtonLabel;
    public TextMeshProUGUI deleteButtonLabel;
    public TextMeshProUGUI titleLabel;

    // Labels that change with the screen mode
    private const string
        LABEL_OPENFOLDER = "Ver directorio",
        LABEL_OPENFOLDER_EN = "Open Folder",
        LABEL_SHARE = "Compartir categoría",
        LABEL_SHARE_EN = "Share Category",
        LABEL_DELETE = "Borrar categoría",
        LABEL_DELETE_EN = "Delete Category",
        LABEL_EDIT = "Editar categorías",
        LABEL_EDIT_EN = "Edit Categories",
        LABEL_CREATOR = "Creador de categorías",
        LABEL_CREATOR_EN = "Category Creator",
        LABEL_SELECTSHARE = "Selecciona la categoría que quieras compartir",
        LABEL_SELECTSHARE_EN = "Select the category you want to share",
        LABEL_SELECTDELETE = "Selecciona la categoría que quieras borrar",
        LABEL_SELECTDELETE_EN = "Select the category you want to delete"
    ;

    // Start is called before the first frame update
    void Start()
    {
        status = Status.Edit;
        CreateCustomCategoryButtons(categoryButtonPrefab, customParent);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        importButtonLabel.text = Localize(LABEL_OPENFOLDER, LABEL_OPENFOLDER_EN);
#endif
    }

    public static void CreateCustomCategoryButtons(GameObject prefab, GameObject parent)
    {
        CustomCategoryFiles.EnsureDirectory();
        foreach (string file in Directory.GetFiles(Const.customDirectory, "*.json"))
        {
            // Skip anything that isn't a playable category.
            if (!CustomCategoryFiles.TryLoad(file, out Category category))
            {
                Debug.LogWarning($"Ignoring invalid custom category file: {file}");
                continue;
            }
            GameObject newGameObject = Instantiate(prefab, parent.transform);
            newGameObject.GetComponentInChildren<CategoryButton>().InitCustom(category, file);
        }
    }

    /// <summary>
    /// Goes to file picker to import a category from a .JSON file.
    /// </summary>
    public void ImportCategory()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        CustomCategoryFiles.EnsureDirectory();
        CustomCategoryFiles.ShowInExplorer(Const.customDirectory);
#endif
#if UNITY_ANDROID
        NativeFilePicker.Permission permission = NativeFilePicker.PickFile((path) =>
            {
                // Validated by content, since shared files are sometimes renamed by the apps they pass through.
                if (path == null || !CustomCategoryFiles.TryLoad(path, out Category category)) // null if the picker was cancelled
                    return;
                string savePath = CustomCategoryFiles.GetPathForTitle(category.title);
                if (CustomCategoryFiles.IsTitleInUse(category.title, null) || File.Exists(savePath))
                {
                    return;
                }
                try
                {
                    CustomCategoryFiles.EnsureDirectory();
                    CustomCategoryFiles.Save(JsonUtility.ToJson(category), savePath, null);
                }
                catch (System.Exception e)
                {
                    Debug.LogException(e);
                    return;
                }
                SceneManager.LoadScene(SceneManager.GetActiveScene().name); // reload to show the imported category
            });
#endif
    }

    public void SetExportMode()
    {
        switch (status)
        {
            case Status.Export:
                status = Status.Edit;
                exportButtonLabel.text = Localize(LABEL_SHARE, LABEL_SHARE_EN);
                titleLabel.text = Localize(LABEL_CREATOR, LABEL_CREATOR_EN);
                break;
            default:
                if (status == Status.Delete)
                    deleteButtonLabel.text = Localize(LABEL_DELETE, LABEL_DELETE_EN);
                status = Status.Export;
                exportButtonLabel.text = Localize(LABEL_EDIT, LABEL_EDIT_EN);
                titleLabel.text = Localize(LABEL_SELECTSHARE, LABEL_SELECTSHARE_EN);
                break;
        }
    }

    public void SetDeleteMode()
    {
        switch (status)
        {
            case Status.Delete:
                status = Status.Edit;
                deleteButtonLabel.text = Localize(LABEL_DELETE, LABEL_DELETE_EN);
                titleLabel.text = Localize(LABEL_CREATOR, LABEL_CREATOR_EN);
                break;
            default:
                if (status == Status.Export)
                    exportButtonLabel.text = Localize(LABEL_SHARE, LABEL_SHARE_EN);
                status = Status.Delete;
                deleteButtonLabel.text = Localize(LABEL_EDIT, LABEL_EDIT_EN);
                titleLabel.text = Localize(LABEL_SELECTDELETE, LABEL_SELECTDELETE_EN);
                break;
        }
    }

    private static string Localize(string text, string textEN)
    {
        return Const.EnglishLocaleActive() ? textEN : text;
    }
}