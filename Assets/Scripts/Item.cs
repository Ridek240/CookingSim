using System.Collections.Generic;
using UnityEngine;

public class Item
{
    public string Name { get; set; }
    public string ItemId { get; set; }

    public Item(string id)
    {
        ItemId = id;

    }

    public override string ToString()
    {
        return ItemId;
    }
}

public class FoodItem : Item
{
    public FoodItem(string id) : base(id)
    {
    }

    public Dictionary<FoodType, float> FoodProperties { get; set; } = new();

    public FoodItem Food(FoodType type, float value)
    {
        FoodProperties[type] = value;
        return this;
    }
}

public enum FoodType
{
    None,
    Meat,
    BirdMeat,
    BugMeat,
    Veggetable,
    Fruit,
    Dairy,
    Egg
}
