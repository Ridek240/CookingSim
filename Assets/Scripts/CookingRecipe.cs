using System.Collections.Generic;

public class CookingRecipe
{
    public string Id { get; }
    public Item Result { get; }
    public int Priority { get; }

    private readonly List<ICookingCondition> conditions = new();

    public CookingRecipe(string id, Item result, int priority = 0)
    {
        Id = id;
        Result = result;
        Priority = priority;
    }

    public CookingRecipe Require(FoodType type, float amount)
    {
        conditions.Add(new FoodTypeMinCondition(type, amount));
        return this;
    }

    public CookingRecipe Max(FoodType type, float amount)
    {
        conditions.Add(new FoodTypeMaxCondition(type, amount));
        return this;
    }

    public CookingRecipe Require(Item item, int amount = 1)
    {
        conditions.Add(new ItemCondition(item, amount));
        return this;
    }

    public CookingRecipe Exclude(FoodType type)
    {
        conditions.Add(new FoodTypeMaxCondition(type, 0));
        return this;
    }

    public bool Matches(CookingContext context)
    {
        foreach (ICookingCondition condition in conditions)
        {
            if (!condition.Matches(context))
                return false;
        }

        return true;
    }
}
public class CookingContext
{
    public IReadOnlyList<Item> Ingredients { get; }

    public CookingContext(IReadOnlyList<Item> ingredients)
    {
        Ingredients = ingredients;
    }

    public float GetValue(FoodType type)
    {
        float total = 0;

        foreach (Item item in Ingredients)
        {
            if (item is not FoodItem food)
                continue;

            if (food.FoodProperties.TryGetValue(type, out float value))
                total += value;
        }

        return total;
    }

    public int Count(Item item)
    {
        int count = 0;

        foreach (Item ingredient in Ingredients)
        {
            if (ingredient == item)
                count++;
        }

        return count;
    }
}
public interface ICookingCondition
{
    bool Matches(CookingContext context);
}

public class FoodTypeMinCondition : ICookingCondition
{
    private readonly FoodType type;
    private readonly float amount;

    public FoodTypeMinCondition(FoodType type, float amount)
    {
        this.type = type;
        this.amount = amount;
    }

    public bool Matches(CookingContext context)
    {
        return context.GetValue(type) >= amount;
    }
}

public class FoodTypeMaxCondition : ICookingCondition
{
    private readonly FoodType type;
    private readonly float amount;

    public FoodTypeMaxCondition(FoodType type, float amount)
    {
        this.type = type;
        this.amount = amount;
    }

    public bool Matches(CookingContext context)
    {
        return context.GetValue(type) <= amount;
    }
}

public class ItemCondition : ICookingCondition
{
    private readonly Item item;
    private readonly int amount;

    public ItemCondition(Item item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }

    public bool Matches(CookingContext context)
    {
        return context.Count(item) >= amount;
    }
}
