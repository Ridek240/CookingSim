using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CookingRecipeRegistry
{
    private static readonly List<CookingRecipe> recipes = new();

    public static IReadOnlyList<CookingRecipe> All => recipes;

    public static CookingRecipe Register(CookingRecipe recipe)
    {
        recipes.Add(recipe);
        return recipe;
    }

    public static CookingRecipe FindRecipe(IReadOnlyList<Item> ingredients)
    {
        CookingContext context = new CookingContext(ingredients);

        List<CookingRecipe> matching = new();

        foreach (CookingRecipe recipe in recipes)
        {
            if (recipe.Matches(context))
                matching.Add(recipe);
        }

        if (matching.Count == 0)
            return null;

        int highestPriority = matching.Max(recipe => recipe.Priority);

        List<CookingRecipe> highest = matching
            .Where(recipe => recipe.Priority == highestPriority)
            .ToList();

        if (highest.Count == 1)
            return highest[0];

        return highest[UnityEngine.Random.Range(0, highest.Count)];
    }
}
