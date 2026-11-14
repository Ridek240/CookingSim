using UnityEngine;

public static class CookingRecipes
{
    public static readonly CookingRecipe Meatballs = CookingRecipeRegistry.Register(new CookingRecipe
    (
        "meatballs",
        Items.Meatballs,
        priority: 1
    ).Require(FoodType.Meat,1).Exclude(FoodType.Dairy));

    public static readonly CookingRecipe Scraps = CookingRecipeRegistry.Register(new CookingRecipe
        (
        "scraps",
        Items.Scraps,
        priority: 0
        ));

    public static readonly CookingRecipe Omlet = CookingRecipeRegistry.Register(
        new CookingRecipe(
            "omlet",
            Items.Omlet,
            priority: 2)).Require(FoodType.Egg, 1).Require(FoodType.Dairy, 1).Exclude(FoodType.Meat);

    public static readonly CookingRecipe VeggieSoup = CookingRecipeRegistry.Register(
        new CookingRecipe(
            "vaggiesoup",
            Items.VeggieSoup,
            priority: 2))
        .Require(FoodType.Veggetable,3).Exclude(FoodType.Dairy).Exclude(FoodType.Meat);

    public static readonly CookingRecipe Brickegg = CookingRecipeRegistry.Register(
        new CookingRecipe(
            "brickegg",
            Items.Brickegg,
            priority: 5)).Require(Items.BigEgg).Require(FoodType.Egg, 1).Require(FoodType.Dairy, 1);
}
