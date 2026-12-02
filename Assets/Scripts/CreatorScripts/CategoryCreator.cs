using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Linq;
using UnityEngine.UI;

/// <summary>
/// This class contains everything related to the creation of categories, and their modification in the Category Editor.
/// </summary>
public class CategoryCreator : MonoBehaviour
{
    public static CategoryCreator creator; // Singleton

    // Category being edited; set before loading the scene, and ignored when creating a new category.
    public static Category originalCategory;
    public static string origFilePath;

    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI WarningText;
    public TextMeshProUGUI PromptCounter_Main;
    public TextMeshProUGUI PromptCounter_List;
    public SceneLoader sceneLoader;
    public SoundEffectPlayer successSound;
    public SoundEffectPlayer failSound;
    public GameObject promptPrefab;
    public GameObject promptParent;
    public GameObject iconButtonPrefab;
    public GameObject iconParent; // GameObject in which icon buttons are placed as children.
    public GameObject UnsavedUI;
    public GameObject PromptUI;
    public GameObject IconUI;
    public TMP_InputField promptInputField;

    private string categoryTitle = "";
    private string description = "";
    private readonly List<string> questions = new();
    private string iconName = Const.DEFAULT_ICON;
    private Image iconImage;
    private bool wereChangesMade = false;
    private int warningsRunning = 0;

    // Warnings
    private const string
        WARNING_EMPTYPROMPT = "No se puede agregar un enunciado vacío.",
        WARNING_EMPTYPROMPT_EN = "Empty prompts cannot be added.",
        WARNING_REPEATPROMPT = "Este enunciado ya fue agregado.",
        WARNING_REPEATPROMPT_EN = "This prompt has already been added.",
        WARNING_EMPTYTITLE = "Debes ponerle un nombre a la categoría.",
        WARNING_EMPTYTITLE_EN = "The category must be named.",
        WARNING_ZEROPROMPTS = "La categoría no tiene suficientes enunciados.",
        WARNING_ZEROPROMPTS_EN = "The category does not have enough prompts.",
        WARNING_EMPTYDESC = "La categoría no tiene una descripción.",
        WARNING_EMPTYDESC_EN = "The category must have a description.",
        WARNING_TITLEINUSE = "Ya existe una categoría con ese nombre.",
        WARNING_TITLEINUSE_EN = "A category with that name already exists.",
        WARNING_SAVEERROR = "No se pudo guardar la categoría.",
        WARNING_SAVEERROR_EN = "The category could not be saved."
    ;

    private static bool IsEditing => !Config.creatingNewCategory;

    void Start()
    {
        creator = this;
        iconImage = GameObject.Find("iconImage").GetComponent<Image>();
        DeleteablePromptController.canDelete = false;
        if (IsEditing)
            LoadOriginalCategory();
        RefreshCounters();
        CreateIconButtons();
    }

    private void LoadOriginalCategory()
    {
        // Files saved by older versions can contain TMP's invisible character, so values are cleaned on load.
        categoryTitle = SetInputText(titleText, CustomCategoryFiles.Normalize(originalCategory.title));
        description = SetInputText(descriptionText, CustomCategoryFiles.Normalize(originalCategory.description));
        IEnumerable<string> prompts = originalCategory.questions
            .Select(CustomCategoryFiles.Normalize)
            .Where(q => q.Length > 0)
            .Distinct();
        foreach (string prompt in prompts)
            AddPromptEntry(prompt);
        wereChangesMade = false; // filling the input fields above triggers their change events
    }

    /// <summary>
    /// Adds an icon button in the icon select sub-screen for every icon available, and selects the edited category's icon.
    /// </summary>
    private void CreateIconButtons()
    {
        foreach (Sprite icon in Resources.LoadAll<Sprite>(""))
        {
            if (IsEditing && icon.name == originalCategory.iconName)
                SetIcon(icon.name, icon);
            GameObject newIconButton = Instantiate(iconButtonPrefab, iconParent.transform);
            newIconButton.GetComponent<IconButton>().SetSprite(icon.name, icon);
        }
    }

    /// <summary>
    /// Reads what the player typed in the input field that contains the given text component.
    /// The text component itself is not used, since TMP appends an invisible character (U+200B) to it.
    /// </summary>
    private static string ReadInput(TextMeshProUGUI textGO){
        TMP_InputField input = textGO.GetComponentInParent<TMP_InputField>();
        return CustomCategoryFiles.Normalize(input != null ? input.text : textGO.text);
    }

    /// <summary>
    /// Writes into the input field that contains the given text component.
    /// </summary>
    /// <returns>The text written.</returns>
    private static string SetInputText(TextMeshProUGUI textGO, string text){
        textGO.GetComponentInParent<TMP_InputField>().text = text;
        return text;
    }

    public void SetIcon(string name, Sprite sprite)
    {
        iconName = name;
        iconImage.sprite = sprite;
    }

    public void AddQuestion()
    {
        string newQuestion = CustomCategoryFiles.Normalize(promptInputField.text);
        promptInputField.text = "";
        if (newQuestion.Length == 0)
            ShowWarning(WARNING_EMPTYPROMPT, WARNING_EMPTYPROMPT_EN);
        else if (questions.Contains(newQuestion))
            ShowWarning(WARNING_REPEATPROMPT, WARNING_REPEATPROMPT_EN);
        else
        {
            wereChangesMade = true;
            AddPromptEntry(newQuestion);
            RefreshCounters();
        }
    }

    public void RemoveQuestion(string prompt)
    {
        if (questions.Remove(prompt))
        {
            wereChangesMade = true;
            RefreshCounters();
        }
    }

    /// <summary>
    /// Adds a prompt to the category, and its entry to the prompt list.
    /// </summary>
    private void AddPromptEntry(string prompt)
    {
        questions.Add(prompt);
        DeleteablePrompt entry = Instantiate(promptPrefab, promptParent.transform).GetComponentInChildren<DeleteablePrompt>();
        entry.SetValue(prompt);
        entry.EnableDeleting(DeleteablePromptController.canDelete);
    }

    private void RefreshCounters()
    {
        PromptCounter_Main.text = questions.Count.ToString();
        PromptCounter_List.text = questions.Count.ToString();
    }

    /// <summary>
    /// Changes the category name according to what is written in the corresponding text space.
    /// </summary>
    public void SetName()
    {
        categoryTitle = ReadInput(titleText);
        wereChangesMade = true;
    }

    /// <summary>
    /// Changes description according to what is written in the corresponding text space.
    /// </summary>
    public void SetDescription()
    {
        description = ReadInput(descriptionText);
        wereChangesMade = true;
    }

    /// <summary>
    /// Determines if the category meets the requirements to be allowed: Having a title, a description and at least a prompt.
    /// If not, informs about it on screen.
    /// </summary>
    /// <returns>Returns true if the category is allowed to be saved.</returns>
    private bool IsCategoryAllowed()
    {
        if (categoryTitle.Length == 0)
            ShowWarning(WARNING_EMPTYTITLE, WARNING_EMPTYTITLE_EN);
        else if (questions.Count == 0)
            ShowWarning(WARNING_ZEROPROMPTS, WARNING_ZEROPROMPTS_EN);
        else if (description.Length == 0)
            ShowWarning(WARNING_EMPTYDESC, WARNING_EMPTYDESC_EN);
        else
            return true;
        return false;
    }

    /// <summary>
    /// Creates a .JSON file of the new category, and returns to the last scene opened if successful.
    /// </summary>
    public void CreateFile()
    {
        if (!IsCategoryAllowed())
        {
            failSound.PlayClip();
            return;
        }
        Category newCustomCategory = new() { title = categoryTitle, description = description, iconName = iconName, questions = questions };
        string categoryString = JsonUtility.ToJson(newCustomCategory);
        CustomCategoryFiles.EnsureDirectory();
        string previousPath = IsEditing ? origFilePath : null;
        string savePath = CustomCategoryFiles.GetPathForTitle(categoryTitle);
        // Never overwrite a different category: neither one with the same title nor one saved in the same file.
        if (CustomCategoryFiles.IsTitleInUse(categoryTitle, previousPath) ||
            CustomCategoryFiles.WouldOverwriteOtherFile(savePath, previousPath))
        {
            failSound.PlayClip();
            ShowWarning(WARNING_TITLEINUSE, WARNING_TITLEINUSE_EN);
            return;
        }
        try
        {
            CustomCategoryFiles.Save(categoryString, savePath, previousPath);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            failSound.PlayClip();
            ShowWarning(WARNING_SAVEERROR, WARNING_SAVEERROR_EN);
            return;
        }
        origFilePath = savePath;
        successSound.PlayClip();
        sceneLoader.LoadLastScene();
    }

    private void ShowWarning(string warning, string warningEN)
    {
        StartCoroutine(ShowWarningText(Const.EnglishLocaleActive() ? warningEN : warning));
    }

    IEnumerator ShowWarningText(string warning)
    {
        warningsRunning++;
        WarningText.enabled = true;
        WarningText.text = warning;
        yield return new WaitForSeconds(3f);
        warningsRunning--;
        if (warningsRunning == 0)
            WarningText.enabled = false;
    }

    /// <summary>
    /// Warns player about unsaved changes if needed; if not, loads last scene
    /// </summary>
    public void YouSureUnsaved(bool yes)
    {
        if (NoNeedToAsk())
        {
            sceneLoader.LoadLastScene();
            return;
        }
        UnsavedUI.SetActive(yes);
    }

    public void ShowCanvas(bool setActive){
        PromptUI.SetActive(setActive);
        RefreshCounters();
    }

    /// <summary>
    /// Enables/Disables the icon selection screen.
    /// </summary>
    public void ShowIconCanvas(bool setActive){
        IconUI.SetActive(setActive);
    }

    /// <summary>
    /// Checks if it should ask the player if they're sure about leaving without changes.
    /// </summary>
    /// <returns>True if there's no need to show a popup about leaving the category creator.</returns>
    private bool NoNeedToAsk()
    {
        if (IsEditing)
            return !wereChangesMade;
        return questions.Count == 0 && description.Length == 0 && categoryTitle.Length == 0;
    }
}
