public static class Items
{
    public static readonly FoodItem Meat = ItemRegistry.Register(new FoodItem("meat").Food(FoodType.Meat,1));
    public static readonly FoodItem BirdMeat = ItemRegistry.Register(new FoodItem("birdmeat").Food(FoodType.BirdMeat,1));
    public static readonly FoodItem Potato = ItemRegistry.Register(new FoodItem("potato").Food(FoodType.Veggetable,1));
    public static readonly FoodItem Tomato = ItemRegistry.Register(new FoodItem("tomato").Food(FoodType.Fruit,1));
    public static readonly FoodItem Egg = ItemRegistry.Register(new FoodItem("egg").Food(FoodType.Egg,1));
    public static readonly FoodItem BigEgg = ItemRegistry.Register(new FoodItem("big_egg").Food(FoodType.Egg,2));
    public static readonly FoodItem Milk = ItemRegistry.Register(new FoodItem("milk").Food(FoodType.Dairy,2));

    public static readonly FoodItem Meatballs = ItemRegistry.Register(new FoodItem("meatballs"));
    public static readonly FoodItem Omlet = ItemRegistry.Register(new FoodItem("omlet"));
    public static readonly FoodItem VeggieSoup = ItemRegistry.Register(new FoodItem("veggiesoup"));
    public static readonly FoodItem Brickegg = ItemRegistry.Register(new FoodItem("brickegg"));
    public static readonly FoodItem Scraps = ItemRegistry.Register(new FoodItem("scraps"));
}