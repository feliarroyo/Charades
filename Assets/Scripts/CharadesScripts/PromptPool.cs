using System.Collections.Generic;
using Random = UnityEngine.Random;

/// <summary>
/// Hands out the prompts of a round, drawn from one category or, in Mash-Up, from several.
/// Prompts come from the session records, so they aren't repeated until their category runs out.
/// </summary>
public class PromptPool
{
    private readonly IReadOnlyList<Category> categories;
    private List<string> currentPrompts; // unused prompts of the category Current was drawn from

    /// <summary>
    /// The prompt last returned by <see cref="Next"/>.
    /// </summary>
    public string Current { get; private set; }

    public PromptPool(IReadOnlyList<Category> categories)
    {
        this.categories = categories;
    }

    /// <summary>
    /// Draws a prompt from a random category of the pool. A category with no unused prompts left starts over.
    /// </summary>
    public string Next()
    {
        Category category = categories[Random.Range(0, categories.Count)];
        currentPrompts = Competition.GetUnusedPrompts(category);
        if (currentPrompts.Count == 0)
            currentPrompts.AddRange(category.questions);
        Current = currentPrompts[Random.Range(0, currentPrompts.Count)];
        return Current;
    }

    /// <summary>
    /// Marks the current prompt as used, so it isn't shown again during the session.
    /// </summary>
    public void ConsumeCurrent()
    {
        currentPrompts.Remove(Current);
    }
}
