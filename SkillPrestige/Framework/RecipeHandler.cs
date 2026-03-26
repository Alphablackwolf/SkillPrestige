using System.Collections.Generic;
using System.Linq;
using SkillPrestige.Logging;
using StardewValley;

namespace SkillPrestige.Framework;

public static class RecipeHandler
{
    private static List<string> CurrentPlayerCraftingRecipes { get; set; } = new();
    private static List<string> CurrentPlayerCookingRecipes { get; set; } = new();

    public static void ResetRecipes()
    {
        Logger.LogVerbose("Recipe Handler - Resetting recipe lists...");
        CurrentPlayerCraftingRecipes = new List<string>();
        CurrentPlayerCookingRecipes = new List<string>();
    }
    public static void LoadRecipes()
    {
        Logger.LogVerbose("Recipe Handler - Loading recipe lists");
        foreach (var key in Game1.player.craftingRecipes.Keys)
            CurrentPlayerCraftingRecipes.Add(key);
        foreach (var key in Game1.player.cookingRecipes.Keys)
            CurrentPlayerCookingRecipes.Add(key);
    }

    public static void CheckForAndHandleAddedRecipes()
    {
        var addedCraftingRecipes = AddedCraftingRecipes().ToList();
        var addedCookingRecipes = AddedCookingRecipes().ToList();

        if (addedCraftingRecipes.Any())
        {
            Logger.LogVerbose("Recipe Handler - New crafting recipe(s) found...");
            foreach (string recipeKey in addedCraftingRecipes)
            {
                foreach (var prestige in PrestigeSet.Instance.Prestiges)
                {
                    prestige.FixDeserializedNulls();
                    if (prestige.CraftingRecipeAmountsToSave.TryGetValue(recipeKey, out int recipeCreationCount))
                    {
                        Logger.LogInformation($"Recipe Handler - {recipeKey} recipe had prior crafting count, {recipeCreationCount}, resetting value...");
                        Game1.player.craftingRecipes[recipeKey] += recipeCreationCount;
                        prestige.CraftingRecipeAmountsToSave.Remove(recipeKey);
                    }
                    CurrentPlayerCraftingRecipes.Add(recipeKey);
                }
            }
        }
        // ReSharper disable once InvertIf
        if (addedCookingRecipes.Any())
        {
            Logger.LogVerbose("Recipe Handler - New cooking recipe(s) found...");
            foreach (string recipeKey in addedCookingRecipes)
            foreach (var prestige in PrestigeSet.Instance.Prestiges)
            {
                if (prestige.CookingRecipeAmountsToSave.TryGetValue(recipeKey, out int recipeCreationCount))
                {
                    Logger.LogInformation($"Recipe Handler - {recipeKey} recipe had prior cooking count, {recipeCreationCount}, resetting value...");
                    Game1.player.cookingRecipes[recipeKey] = recipeCreationCount;
                    prestige.CookingRecipeAmountsToSave.Remove(recipeKey);
                }

                CurrentPlayerCookingRecipes.Add(recipeKey);
            }
        }
    }

    private static IEnumerable<string> AddedCraftingRecipes()
    {
        return Game1.player.craftingRecipes.Keys.Where(key => !CurrentPlayerCraftingRecipes.Contains(key));
    }

    private static IEnumerable<string> AddedCookingRecipes()
    {
        return Game1.player.cookingRecipes.Keys.Where(key => !CurrentPlayerCookingRecipes.Contains(key));
    }
}
