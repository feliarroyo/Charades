using UnityEngine;
using System.Collections;
using System.IO;
using UnityEngine.SceneManagement;
using UnityEditor;
using TMPro;
using UnityEngine.Analytics;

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

    // Start is called before the first frame update
    void Start()
    {
        status = Status.Edit;
        CreateCustomCategoryButtons(categoryButtonPrefab, customParent, true);
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        importButtonLabel.text = "Ver directorio";
#endif
    }

    public static void CreateCustomCategoryButtons(GameObject prefab, GameObject parent, bool singleSelect = false)
    {
        CategoryCreator.CreateCustomDirectory();
        foreach (string file in Directory.GetFiles(Const.customDirectory, "*.json"))
        {
            string json;
            try
            {
                json = File.ReadAllText(file);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Could not read custom category file {file}: {e.Message}");
                continue;
            }
            // Skip anything that isn't a playable category.
            if (!CustomCategoryFiles.TryParse(json, out Category category))
            {
                Debug.LogWarning($"Ignoring invalid custom category file: {file}");
                continue;
            }
            GameObject newGameObject = Instantiate(prefab, parent.transform);
            newGameObject.GetComponentInChildren<CategoryButton_Custom>().jsonCategoryName = Path.GetFileNameWithoutExtension(file);
            newGameObject.GetComponentInChildren<CategoryButton_Custom>().jsonCategory = new TextAsset(JsonUtility.ToJson(category));
            newGameObject.GetComponentInChildren<CategoryButton_Custom>().customFilePath = file;
            if (singleSelect)
                newGameObject.GetComponentInChildren<CategoryButton_Custom>().SetSingleSelect();
        }
    }

    /// <summary>
    /// Goes to file picker to import a category from a .JSON file.
    /// </summary>
    public void ImportCategory()
    {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR
        string filePath = Application.persistentDataPath + "/customCategories";
        ShowCustomFolder(filePath);
#endif
#if UNITY_ANDROID
        NativeFilePicker.Permission permission = NativeFilePicker.PickFile((path) =>
            {
                if (path == null) // picker cancelled
                    return;
                string json;
                try
                {
                    json = File.ReadAllText(path);
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"Could not read imported file {path}: {e.Message}");
                    return;
                }
                // Validated by content, since shared files are sometimes renamed by the apps they pass through.
                if (!CustomCategoryFiles.TryParse(json, out Category category))
                {
                    return;
                }
                string savePath = CustomCategoryFiles.GetPathForTitle(category.title);
                if (CustomCategoryFiles.IsTitleInUse(category.title, null) || File.Exists(savePath))
                {
                    return;
                }
                try
                {
                    CategoryCreator.CreateCustomDirectory();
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

    public void ShowCustomFolder(string filePath)
    {
        filePath = filePath.Replace(@"/", @"\");   // explorer doesn't like front slashes
        System.Diagnostics.Process.Start("explorer.exe", filePath);
    }

    public void SetExportMode()
    {
        switch (status)
        {
            case Status.Export:
                status = Status.Edit;
                exportButtonLabel.text = "Compartir categoría";
                titleLabel.text = "Creador de categorías";
                break;
            default:
                if (status == Status.Delete)
                    deleteButtonLabel.text = "Borrar categoría";
                status = Status.Export;
                exportButtonLabel.text = "Editar categorías";
                titleLabel.text = "Selecciona la categoría que quieras compartir";
                break;
        }
    }

    public void SetDeleteMode()
    {
        switch (status)
        {
            case Status.Delete:
                status = Status.Edit;
                deleteButtonLabel.text = "Borrar categoría";
                titleLabel.text = "Creador de categorías";
                break;
            default:
                if (status == Status.Export)
                    exportButtonLabel.text = "Compartir categoría";
                status = Status.Delete;
                deleteButtonLabel.text = "Editar categorías";
                titleLabel.text = "Selecciona la categoría que quieras borrar";
                break;
        }
    }
}