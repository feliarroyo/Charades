using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization;

/// <summary>
/// This class contains the behavior related to the buttons used for each category.
/// </summary>
public class CategoryButton : MonoBehaviour
{
    public TextMeshProUGUI categoryName; // text space for the name
    public Button buttonComponent; // button image
    public TextAsset jsonCategory; // json file containing all information
    public string jsonCategoryName;
    public Image categoryImage; // category symbol on the button
    protected Category category;
    protected bool singleSelect;
    protected ColorBlock unselectedColor;
    protected ColorBlock selectedColor;

    // Competition Position Mark
    public GameObject mark;
    public TextMeshProUGUI markText;
    protected int position;
    public string customFilePath = "";

    // Start is called before the first frame update
    async void Start()
    {
        await LocalizationSettings.InitializationOperation.Task;
        LoadCategoryInfo();
        // Define colors for different states
        unselectedColor = SetColor(unselectedColor, Color.white);
        selectedColor = SetColor(selectedColor, Color.green);
        // Initialize color value depending on previous game state and game type
        if (Competition.ContainsCategory(category) && (Competition.gameType != Const.GameModes.QuickPlay))
        {
            SetCategory_selected();
        }
        else
        {
            buttonComponent.colors = unselectedColor;
        }
        Debug.Log("At the end, JSON is now: " + jsonCategory.name);
    }

    protected virtual void LoadCategoryInfo(){
        category = CategoryDatabase.Get(jsonCategoryName);
        //category = JSONReader.GetCategory(jsonCategory);
        categoryName.text = category.title;
        Sprite categorySprite = Resources.Load<Sprite>(category.iconName);
        categoryImage.sprite = Resources.Load<Sprite>(categorySprite == null? "default" : category.iconName);
        
    }
    
    public void SetCategory() {
        if (!singleSelect){
            Competition.AddCategory(category);
            if (Competition.gameType == Const.GameModes.Competition)
                RefreshCompetitionMarks();
        }
        switch (Competition.gameType){
            case Const.GameModes.QuickPlay:
                Competition.StartCompetition();
                SceneManager.LoadScene(Const.SCENE_PRESENT);
                return;
            case Const.GameModes.Competition:
                break;
            default:
                break;
        }
        ChangeButtonColors();
    }

    /// <summary>
    /// Change the color of the button, from selected to unselected and vice versa.
    /// </summary>
    private void ChangeButtonColors(){
        if (buttonComponent.colors.Equals(unselectedColor))
            buttonComponent.colors = selectedColor;
        else
            buttonComponent.colors = unselectedColor;
    }

    public void SetCategoryAsEdit() {
        CategoryCreator.originalCategory = category;
        CategoryCreator.origFilePath = customFilePath;
    }

    public void SetSingleSelect(){
        singleSelect = true;
    }

    public void SetCategory_unselected(){
        CategorySelect.selectedCatButtons.Remove(this);
        buttonComponent.colors = unselectedColor;
        mark.SetActive(false);
    }

    public void SetCategory_selected(){
        buttonComponent.colors = selectedColor;
        if (Competition.gameType == Const.GameModes.Competition) {
            // The position is read straight from the selection order, so it stays correct even if
            // the selection was made in another mode (e.g. Mash-Up) or the button list is stale.
            mark.SetActive(true);
            position = Competition.GetCategoryPosition(category) + 1;
            markText.text = position.ToString();
            if (!CategorySelect.selectedCatButtons.Contains(this))
                CategorySelect.selectedCatButtons.Add(this);
        }
    }

    /// <summary>
    /// Recalculates the order mark of every category button in the scene from the current selection,
    /// and rebuilds the list of selected buttons in that same order.
    /// </summary>
    private static void RefreshCompetitionMarks(){
        CategorySelect.selectedCatButtons.Clear();
        CategoryButton[] buttons = FindObjectsOfType<CategoryButton>(true);
        CategoryButton[] ordered = new CategoryButton[Competition.categories.Count];
        foreach (CategoryButton cb in buttons){
            if (cb.category == null || cb.mark == null) // button still loading its data, or has no mark
                continue;
            int index = Competition.GetCategoryPosition(cb.category);
            bool isSelected = index >= 0;
            cb.mark.SetActive(isSelected);
            if (!isSelected)
                continue;
            cb.position = index + 1;
            cb.markText.text = cb.position.ToString();
            ordered[index] = cb;
        }
        foreach (CategoryButton cb in ordered){
            if (cb != null)
                CategorySelect.selectedCatButtons.Add(cb);
        }
    }

    public void RemoveCategory(){
        Competition.RemoveCategory(category);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="cb"></param>
    /// <param name="color"></param>
    private ColorBlock SetColor(ColorBlock cb, Color color){
        cb = buttonComponent.colors;
        cb.normalColor = color;
        cb.selectedColor = color;
        return cb;
    }

    public string GetFileName(){
        return category.title.Replace(' ', '_');
    }
}
