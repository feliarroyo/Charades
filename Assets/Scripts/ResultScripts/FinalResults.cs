using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class FinalResults : MonoBehaviour
{
    public TextMeshProUGUI winner_team_text;
    public TextMeshProUGUI name_text;
    public TextMeshProUGUI score_text;
    public TextMeshProUGUI changeCatText;
    private List<int> scores;
    private bool tiedGame;
    private int winnerIndex, winnerScore;

    // Start is called before the first frame update
    void Start()
    {
        CountAllScores();
        WriteScreen();    
    }

    private void WriteScreen(){
        if (!Settings.TeamsEnabled) // Single-player game
            WriteText(Strings.Get("gameOverTitle"), Strings.Get("scoreLabel"), $"{scores[0]}");
        else
        {
            string header = tiedGame ? Strings.Get("tieTitle") : Strings.Get("winnerTitle", Competition.GetTeamName(winnerIndex));
            WriteText(header, GetAllTeamNameText(), GetAllTeamScoreText());
        }
        // Quick Play only has one category to change
        bool singleCategory = Competition.gameType == Const.GameModes.QuickPlay;
        changeCatText.text = Strings.Get(singleCategory ? "changeCategoryButton" : "changeCategoriesButton");
    }
    // currently hard-coded for two teams, change for potentially larger numbers of teams.
    private string GetAllTeamScoreText()
    {
        if (scores[0] < scores[1])
            return $"{GetTeamScoreText(1)}\n{GetTeamScoreText(0)}";
        else
            return $"{GetTeamScoreText(0)}\n{GetTeamScoreText(1)}";
    }

    private string GetAllTeamNameText(){
        if (scores[0] < scores[1])
            return $"{GetTeamNameText(1)}\n{GetTeamNameText(0)}";
        else
            return $"{GetTeamNameText(0)}\n{GetTeamNameText(1)}";
    }

    // Returns score text formatted to be written per team.
    private string GetTeamScoreText(int i){
        bool isWinner = scores[i]==winnerScore;
        return $"{(isWinner? $"<color=green>{scores[i]}</color>" : $"{scores[i]}")}";
    }

    private string GetTeamNameText(int i){
        bool isWinner = scores[i]==winnerScore;
        return isWinner ? $"<color=green>{Competition.GetTeamName(i)}</color>" : Competition.GetTeamName(i);

        
    }
    
    // Writes winner and score texts.
    private void WriteText(string winner, string name, string score){
        winner_team_text.text = winner;
        score_text.text = score;
        name_text.text = name;
    }

    // Gets every team's scores.
    private void CountAllScores(){
        scores = new List<int>();
        winnerIndex = -1;
        winnerScore = -1;
        tiedGame = false;
        for (int i = 0; i < Settings.TeamCount; i++){
            int newScore = CountScore(i);
            scores.Add(newScore);
            if (newScore > winnerScore){
                winnerScore = newScore;
                winnerIndex = i;
                tiedGame = false;
            }
            else if (newScore == winnerScore){
                tiedGame = true;
            }
        }
    }

    // Gets total score of a given team.
    private int CountScore(int team){
        int i = 0;
        foreach (int j in Competition.scores[team]){
            i += j;
        }
        return i;
    }
}