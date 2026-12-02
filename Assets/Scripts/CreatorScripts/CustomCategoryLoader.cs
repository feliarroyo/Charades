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

    // String table keys of the labels that change with the screen mode
    private const string
        LABEL_OPENFOLDER = "openFolderButton",
        LABEL_SHARE = "shareCategoryButton",
        LABEL_DELETE = "deleteCategoryButton",
        LABEL_EDIT = "editCategoriesButton",
        LABEL_CREATOR = "categoryCreatorHeader",
        LABEL_SELECTSHARE = "selectShareTitle",
        LABEL_SELECTDELETE = "selectDeleteTitle"
    ;

    // Start is called before the first frame update
    void Start()
    {
        status = Status.Edit;
        CreateCustomCategoryButtons(categoryButtonPrefab, customParent);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        importButtonLabel.text = Strings.Get(LABEL_OPENFOLDER);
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
                exportButtonLabel.text = Strings.Get(LABEL_SHARE);
                titleLabel.text = Strings.Get(LABEL_CREATOR);
                break;
            default:
                if (status == Status.Delete)
                    deleteButtonLabel.text = Strings.Get(LABEL_DELETE);
                status = Status.Export;
                exportButtonLabel.text = Strings.Get(LABEL_EDIT);
                titleLabel.text = Strings.Get(LABEL_SELECTSHARE);
                break;
        }
    }

    public void SetDeleteMode()
    {
        switch (status)
        {
            case Status.Delete:
                status = Status.Edit;
                deleteButtonLabel.text = Strings.Get(LABEL_DELETE);
                titleLabel.text = Strings.Get(LABEL_CREATOR);
                break;
            default:
                if (status == Status.Export)
                    exportButtonLabel.text = Strings.Get(LABEL_SHARE);
                status = Status.Delete;
                deleteButtonLabel.text = Strings.Get(LABEL_EDIT);
                titleLabel.text = Strings.Get(LABEL_SELECTDELETE);
                break;
        }
    }

}