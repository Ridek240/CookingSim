using System.Collections.Generic;
using UnityEngine;

public class ItemRegistry : MonoBehaviour
{
    private static readonly List<Item> items = new();

    public static IReadOnlyList<Item> All => items;

    public static T Register<T>(T item) where T : Item
    {
        items.Add(item);
        return item;
    }
}
