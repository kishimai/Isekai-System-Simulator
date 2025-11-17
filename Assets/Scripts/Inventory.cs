using System.Collections.Generic;
using UnityEngine;

public class Inventory
{
    public List<ItemDef> items = new List<ItemDef>();
    public int capacity = 30;

    public bool AddItem(ItemDef def)
    {
        if (items.Count >= capacity) return false;
        items.Add(def);
        return true;
    }

    public bool RemoveItem(ItemDef def) => items.Remove(def);
}
