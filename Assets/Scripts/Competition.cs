using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Keeps the state of a game session: the categories selected in the menu, and the match being played.
/// When a match starts, the selection is turned into a list of rounds, each one being the categories
/// its prompts are drawn from. That list is all the game modes differ in:
/// Quick Play is a single round, Competition is a round per category, and Mash-Up repeats every category in each round.
/// </summary>
public static class Competition
{
    public static Const.GameModes gameType = Const.GameModes.QuickPlay;

    /// <summary>
    /// Raised when categories are selected or unselected.
    /// </summary>
    public static event Action SelectionChanged;

    // keeps track of the unused prompts of each category during a session
    // in order to avoid repeating them when playing a category repeatedly
    private static readonly Dictionary<string, List<string>> unusedPrompts = new();
    public static List<Category> categories = new(); // categories selected in the menu, in selection order
    private static List<IReadOnlyList<Category>> rounds = new();
    public static List<string> teamNames = new() { Const.DEFAULT_TEAM1, Const.DEFAULT_TEAM2 };
    public static Dictionary<int, List<int>> scores = new();
    private static int currentRound = 0;
    private static int currentTeam = 0;

    /// <summary>
    /// Selects a category if not selected yet; otherwise, unselects it.
    /// </summary>
    public static void ToggleCategory(Category cat)
    {
        if (!categories.Remove(cat))
            categories.Add(cat);
        SelectionChanged?.Invoke();
    }

    /// <summary>
    /// Unselects all categories currently selected.
    /// </summary>
    public static void ClearCategories()
    {
        categories.Clear();
        SelectionChanged?.Invoke();
    }

    /// <summary>
    /// Removes category from selection, if currently selected.
    /// </summary>
    public static void RemoveCategory(Category cat)
    {
        if (categories.Remove(cat))
            SelectionChanged?.Invoke();
    }

    /// <returns>Whether the category parameter is currently selected/in use or not.</returns>
    public static bool ContainsCategory(Category cat)
    {
        return categories.Contains(cat);
    }

    /// <returns>The position within the selection in which the category is placed, or -1 if not selected.</returns>
    public static int GetCategoryPosition(Category cat)
    {
        return categories.IndexOf(cat);
    }

    public static bool HasCategories()
    {
        return gameType == Const.GameModes.QuickPlay || categories.Count != 0;
    }

    /// <summary>
    /// Starts a match with the given categories, according to the current game mode.
    /// </summary>
    public static void StartCompetition(IEnumerable<Category> chosen)
    {
        List<Category> chosenList = chosen.ToList();
        rounds = gameType == Const.GameModes.MashUp
            ? Enumerable.Repeat<IReadOnlyList<Category>>(chosenList, PlayerPrefs.GetInt(Const.MASHUP_ROUND_COUNT, 1)).ToList()
            : chosenList.Select(c => (IReadOnlyList<Category>)new[] { c }).ToList();
        RestartCompetition();
    }

    /// <summary>
    /// Plays the current match again from the start.
    /// </summary>
    public static void RestartCompetition()
    {
        currentRound = 0;
        currentTeam = 0;
        for (int i = 0; i < PlayerPrefs.GetInt(Const.PREF_TEAM_COUNT, 1); i++)
        {
            scores[i] = new List<int>();
        }
    }

    /// <returns>Category presented in the current round. Rounds drawing from several categories show the Mash-Up category.</returns>
    public static Category GetCategory()
    {
        IReadOnlyList<Category> round = rounds[currentRound];
        if (round.Count == 1)
            return round[0];
        return new Category()
        {
            title = Const.MASHUP_NAME,
            description = Const.EnglishLocaleActive() ? Const.MASHUP_DESC_EN : Const.MASHUP_DESC,
            iconName = Const.MASHUP_ICON,
            questions = new()
        };
    }

    /// <returns>Prompt pool for the current round.</returns>
    public static PromptPool GetPromptPool()
    {
        return new PromptPool(rounds[currentRound]);
    }

    /// <returns>The live list of prompts of the category not used yet in the session.</returns>
    public static List<string> GetUnusedPrompts(Category c)
    {
        if (!unusedPrompts.TryGetValue(c.title, out List<string> prompts))
        {
            prompts = new(c.questions);
            unusedPrompts[c.title] = prompts;
        }
        return prompts;
    }

    /// <summary>
    /// Registers the score passed as parameter for the current team playing, and moves on to the next turn.
    /// </summary>
    public static void RegisterScore(int score)
    {
        scores[currentTeam].Add(score);
        if (currentTeam < PlayerPrefs.GetInt(Const.PREF_TEAM_COUNT, 1) - 1)
            currentTeam++;
        else
        {
            currentTeam = 0;
            currentRound++;
        }
    }

    /// <returns>True if the game is over, and False if there are rounds left to play.</returns>
    public static bool IsGameOver()
    {
        return currentRound == rounds.Count;
    }

    public static string GetNextTeamName()
    {
        if (PlayerPrefs.GetInt(Const.PREF_TEAM_COUNT, 1) == 1)
            return Const.NOTEAM;
        return teamNames[currentTeam];
    }

    public static void SetTeamName(int i, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) // Use default names, aren't saved as prefs.
        {
            if (i == 0)
                name = Const.EnglishLocaleActive() ? Const.DEFAULT_TEAM1_EN : Const.DEFAULT_TEAM1;
            else if (i == 1)
                name = Const.EnglishLocaleActive() ? Const.DEFAULT_TEAM2_EN : Const.DEFAULT_TEAM2;
        }
        else // Custom name provided, save it
        {
            PlayerPrefs.SetString("Team" + (i + 1), name);
        }
        teamNames[i] = name;
    }

    public static void SetGameType(Const.GameModes id)
    {
        gameType = id;
    }
}
