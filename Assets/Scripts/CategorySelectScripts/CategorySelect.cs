using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

/// <summary>
/// This class sets up the CategorySelect scene. This includes storing selected CategoryButtons and creating custom buttons.
/// </summary>
public class CategorySelect : MonoBehaviour
{
    // custom categories attributes
    public GameObject categoryButtonPrefab;
    public GameObject customParent;
    private List<GameObject> multipleCategoryButtons; // only shown while several categories can be played (f.e. Clean Categories and Play)

    // Start is called before the first frame update
    void Start()
    {
        Config.MenuConfig();
        
        // teams get last used named, or default values if first time
        Competition.SetTeamName(0, PlayerPrefs.GetString(Const.PREF_TEAM1, ""));
        Competition.SetTeamName(1, PlayerPrefs.GetString(Const.PREF_TEAM2, ""));
        multipleCategoryButtons = new List<GameObject>(GameObject.FindGameObjectsWithTag("Button"));
        Competition.SelectionChanged += RefreshMultipleCategoryButtons;
        RefreshMultipleCategoryButtons();
        // creates buttons for custom categories saved in AppData
        CustomCategoryLoader.CreateCustomCategoryButtons(categoryButtonPrefab, customParent);
    }

    void OnDestroy()
    {
        Competition.SelectionChanged -= RefreshMultipleCategoryButtons;
    }

    private void RefreshMultipleCategoryButtons()
    {
        bool show = Competition.gameType != Const.GameModes.QuickPlay && Competition.categories.Count > 0;
        foreach (GameObject go in multipleCategoryButtons)
            go.SetActive(show);
    }
}