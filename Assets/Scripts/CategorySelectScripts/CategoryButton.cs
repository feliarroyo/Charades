using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization.Settings;

/// <summary>
/// This class contains the behavior related to the buttons used for each category.
/// </summary>
public class CategoryButton : MonoBehaviour
{
    public TextMeshProUGUI categoryName; // text space for the name
    public Button buttonComponent; // button image
    public string jsonCategoryName; // name of a built-in category in the category database
    public Image categoryImage; // category symbol on the button

    // Competition Position Mark
    public GameObject mark;
    public TextMeshProUGUI markText;

    private ColorBlock unselectedColor;
    private ColorBlock selectedColor;

    public Category Category { get; private set; }
    /// <summary>
    /// File a custom category was loaded from, or null for built-in categories.
    /// </summary>
    public string CustomFilePath { get; private set; }

    /// <summary>
    /// Sets up the button for a custom category. Must be called before the button starts.
    /// </summary>
    public void InitCustom(Category category, string filePath)
    {
        Category = category;
        CustomFilePath = filePath;
    }

    async void Start()
    {
        await LocalizationSettings.InitializationOperation.Task;
        Category ??= CategoryDatabase.Get(jsonCategoryName);
        categoryName.text = Category.title;
        categoryImage.sprite = Icons.Load(Category.iconName);
        unselectedColor = ColorsWith(Color.white);
        selectedColor = ColorsWith(Color.green);
        // Initialize color value depending on previous game state and game type
        if (Competition.ContainsCategory(Category) && (Competition.gameType != Const.GameModes.QuickPlay))
            SetCategory_selected();
        else
            buttonComponent.colors = unselectedColor;
    }

    public void SetCategory() {
        if (Competition.gameType == Const.GameModes.QuickPlay){
            Competition.StartCompetition(new[] { Category });
            SceneManager.LoadScene(Const.SCENE_PRESENT);
            return;
        }
        Competition.ToggleCategory(Category);
        if (Competition.gameType == Const.GameModes.Competition)
            RefreshCompetitionMarks();
        buttonComponent.colors = Competition.ContainsCategory(Category) ? selectedColor : unselectedColor;
    }

    public void SetCategoryAsEdit() {
        CategoryCreator.originalCategory = Category;
        CategoryCreator.origFilePath = CustomFilePath;
    }

    public void SetCategory_unselected(){
        buttonComponent.colors = unselectedColor;
        mark.SetActive(false);
    }

    public void SetCategory_selected(){
        buttonComponent.colors = selectedColor;
        if (Competition.gameType == Const.GameModes.Competition) {
            // The position is read straight from the selection order, so it stays correct even if
            // the selection was made in another mode (e.g. Mash-Up) or the button list is stale.
            mark.SetActive(true);
            markText.text = (Competition.GetCategoryPosition(Category) + 1).ToString();
        }
    }

    /// <summary>
    /// Recalculates the order mark of every category button in the scene from the current selection.
    /// </summary>
    private static void RefreshCompetitionMarks(){
        foreach (CategoryButton cb in FindObjectsOfType<CategoryButton>(true)){
            if (cb.Category == null || cb.mark == null) // button still loading its data, or has no mark
                continue;
            int index = Competition.GetCategoryPosition(cb.Category);
            cb.mark.SetActive(index >= 0);
            if (index >= 0)
                cb.markText.text = (index + 1).ToString();
        }
    }

    /// <returns>The button's current colors, using the given color for its normal and selected states.</returns>
    private ColorBlock ColorsWith(Color color){
        ColorBlock colors = buttonComponent.colors;
        colors.normalColor = color;
        colors.selectedColor = color;
        return colors;
    }
}
