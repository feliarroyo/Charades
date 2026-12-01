using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class CompetitionWrapper : MonoBehaviour
// wrapper used to allow OnClick method calls to Competition
{
    public void ClearCategories(){
        Competition.ClearCategories();
        foreach (CategoryButton cg in FindObjectsOfType<CategoryButton>())
        {
            cg.SetCategory_unselected();
        }
    }

    /// <summary>
    /// Starts a match with the categories selected in the menu.
    /// </summary>
    public void StartSelectedCategories(){
        Competition.StartCompetition(Competition.categories);
    }

    /// <summary>
    /// Plays the last match again.
    /// </summary>
    public void RestartCompetition(){
        Competition.RestartCompetition();
    }

    public void LoadNextScene(string sceneName){
        // loads scene
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Sets team name for the parameter giving (with first team being i=0).
    /// </summary>
    /// <param name="i">Team index number to set name</param>
    public void SetTeamName(int i){
        TMP_InputField input = GetComponent<TMP_InputField>();
        Competition.SetTeamName(i, input.text);
    }

    public void SetMenuConfig(){
        Config.MenuConfig();
    }

    public void SetGameplayConfigIfCategories(){
        if (Competition.HasCategories()){
            Config.GameplayConfig();
        }
    }

    public void SetGameType(int gameType){
        Competition.SetGameType((Const.GameModes) gameType);
    }
}
