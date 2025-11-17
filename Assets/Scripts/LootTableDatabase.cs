using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LootEntry { public string itemId; public int weight; }
[Serializable]
public class LootTable { public string id; public List<LootEntry> entries; }
[Serializable]
public class LootTableList { public List<LootTable> lootTables; }
[Serializable]
public class ItemDefList { public List<ItemDef> items; }

public class LootTableDatabase : MonoBehaviour
{
    public string lootResource = "loot_tables";
    public string itemsResource = "items";
    public List<LootTable> tables;
    public List<ItemDef> items;
    private System.Random rnd = new System.Random();

    void Awake() { Load(); }

    public void Load()
    {
        var txt = Resources.Load<TextAsset>(lootResource);
        if (txt != null)
        {
            var list = JsonUtility.FromJson<LootTableList>(txt.text);
            tables = list?.lootTables ?? new List<LootTable>();
        }
        var itxt = Resources.Load<TextAsset>(itemsResource);
        if (itxt != null)
        {
            var ilist = JsonUtility.FromJson<ItemDefList>(itxt.text);
            items = ilist?.items ?? new List<ItemDef>();
        }
    }

    public ItemDef GetItemById(string id) => items.Find(i => i.id == id);

    public ItemDef PickFromLootTable(string tableId)
    {
        var t = tables.Find(x => x.id == tableId);
        if (t == null || t.entries == null || t.entries.Count == 0) return null;
        int total = 0;
        foreach (var e in t.entries) total += e.weight;
        int pick = rnd.Next(total);
        int acc = 0;
        foreach (var e in t.entries)
        {
            acc += e.weight;
            if (pick < acc) return GetItemById(e.itemId);
        }
        return null;
    }
}
