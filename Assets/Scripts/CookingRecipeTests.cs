using NUnit.Framework;
using System.Collections.Generic;

public class CookingRecipeTests
{
    private CookingRecipe Cook(params Item[] ingredients)
    {
        return CookingRecipeRegistry.FindRecipe(
            new List<Item>(ingredients)
        );
    }

    // 1. Zwyk³e miêso -> Meatballs
    [Test]
    public void Meat_Creates_Meatballs()
    {
        CookingRecipe result = Cook(
            Items.Meat
        );

        Assert.AreSame(CookingRecipes.Meatballs, result);
    }

    // 2. Dwa miêsa nadal -> Meatballs
    [Test]
    public void Two_Meat_Create_Meatballs()
    {
        CookingRecipe result = Cook(
            Items.Meat,
            Items.Meat
        );

        Assert.AreSame(CookingRecipes.Meatballs, result);
    }

    // 3. Egg + Milk -> Omlet
    [Test]
    public void Egg_And_Milk_Create_Omlet()
    {
        CookingRecipe result = Cook(
            Items.Egg,
            Items.Milk
        );

        Assert.AreSame(CookingRecipes.Omlet, result);
    }

    // 4. BigEgg + Milk pasuje do Omlet i Brickegg,
    // ale Brickegg ma wiêkszy priority
    [Test]
    public void BigEgg_And_Milk_Create_Brickegg()
    {
        CookingRecipe result = Cook(
            Items.BigEgg,
            Items.Milk
        );

        Assert.AreSame(CookingRecipes.Brickegg, result);
    }

    // 5. Zwyk³e Egg nie mo¿e stworzyæ Brickegg,
    // bo Brickegg wymaga konkretnego Items.BigEgg
    [Test]
    public void Normal_Egg_And_Milk_Do_Not_Create_Brickegg()
    {
        CookingRecipe result = Cook(
            Items.Egg,
            Items.Milk
        );

        Assert.AreNotSame(CookingRecipes.Brickegg, result);
        Assert.AreSame(CookingRecipes.Omlet, result);
    }

    // 6. Trzy ziemniaki -> VeggieSoup
    [Test]
    public void Three_Potatoes_Create_VeggieSoup()
    {
        CookingRecipe result = Cook(
            Items.Potato,
            Items.Potato,
            Items.Potato
        );

        Assert.AreSame(CookingRecipes.VeggieSoup, result);
    }

    // 7. Dwa ziemniaki to za ma³o -> Scraps
    [Test]
    public void Two_Potatoes_Create_Scraps()
    {
        CookingRecipe result = Cook(
            Items.Potato,
            Items.Potato
        );

        Assert.AreSame(CookingRecipes.Scraps, result);
    }

    // 8. Meat + Milk:
    // Meatballs odpada przez Dairy
    // Omlet odpada przez brak Egg
    // wiêc Scraps
    [Test]
    public void Meat_And_Milk_Create_Scraps()
    {
        CookingRecipe result = Cook(
            Items.Meat,
            Items.Milk
        );

        Assert.AreSame(CookingRecipes.Scraps, result);
    }

    // 9. Meat + Egg + Milk:
    // Meatballs odpada przez Dairy
    // Omlet odpada przez Meat
    // wiêc Scraps
    [Test]
    public void Meat_Egg_And_Milk_Create_Scraps()
    {
        CookingRecipe result = Cook(
            Items.Meat,
            Items.Egg,
            Items.Milk
        );

        Assert.AreSame(CookingRecipes.Scraps, result);
    }

    // 10. Tomato nie spe³nia ¿adnej w³aœciwej receptury
    // wiêc fallback -> Scraps
    [Test]
    public void Tomato_Creates_Scraps()
    {
        CookingRecipe result = Cook(
            Items.Tomato
        );

        Assert.AreSame(CookingRecipes.Scraps, result);
    }
}