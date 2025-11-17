using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StructureType
{
    public string id;
    public string displayName;
    public int rarity;
    public string colorHex;
    public string description;
    public string behavior; // e.g. "Loot", "Heal", "SpawnEnemy", custom
    public string lootTableId;
    public float spawnRate = 1f;
    public int healAmount = 0;
    // add other behavior-specific fields as needed

    public Color GetColor()
    {
        if (ColorUtility.TryParseHtmlString(colorHex, out Color c)) return c;
        return Color.white;
    }
}

[Serializable]
public class StructureTypeList { public List<StructureType> structures; }

public class StructureDataLoader : MonoBehaviour
{
    public string resourcePath = "structures";
    public List<StructureType> types;

    void Awake() => Load();

    public void Load()
    {
        var txt = Resources.Load<TextAsset>(resourcePath);
        if (txt == null)
        {
            Debug.LogError("structures.json not found in Resources.");
            types = new List<StructureType>();
            return;
        }
        var list = JsonUtility.FromJson<StructureTypeList>(txt.text);
        types = list?.structures ?? new List<StructureType>();
        Debug.Log($"Loaded {types.Count} structure types.");
    }

    public StructureType PickRandomByRarity(System.Random rnd = null)
    {
        if (types == null || types.Count == 0) return null;
        if (rnd == null) rnd = new System.Random();
        int total = 0;
        foreach (var t in types) total += Mathf.Max(0, t.rarity);
        if (total <= 0) return types[rnd.Next(types.Count)];
        int pick = rnd.Next(total);
        int accum = 0;
        foreach (var t in types)
        {
            accum += Mathf.Max(0, t.rarity);
            if (pick < accum) return t;
        }
        return types[types.Count - 1];
    }

    public StructureType GetById(string id)
    {
        return types.Find(t => t.id == id);
    }
}
