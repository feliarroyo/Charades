using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Presentation : MonoBehaviour
{
    public TextMeshProUGUI team_text;
    public TextMeshProUGUI title_text;
    public TextMeshProUGUI desc_text;
    public Category current_category;
    public Image categoryImage;

    // Start is called before the first frame update
    void Start()
    {
        team_text.text = Settings.TeamsEnabled
            ? Strings.Get("teamTurn", Competition.GetNextTeamName())
            : Strings.Get("noTeamTurn");
        LoadCurrentCategory();
    }

    private void LoadCurrentCategory(){
        current_category = Competition.GetCategory();
        title_text.text = current_category.title;
        desc_text.text = current_category.description;
        categoryImage.sprite = Icons.Load(current_category.iconName);
    }

}
