using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerSaveData
{
    public int level, exp, hp, mp, maxHP, maxMP;
    public int strength, agility, vitality, intelligence, perception;
    public int currentNodeId;
    public List<string> inventoryItemIds;
}

public class PlayerController : MonoBehaviour
{
    public PlayerStats stats = new PlayerStats();
    public int currentNodeId = 0;
    public WorldGenerator world;
    public UIManager ui;
    public Inventory inventory = new Inventory();
    public SkillDatabase skillDB;
    public List<Skill> learnedSkills = new List<Skill>();

    public float travelTime = 1.0f;
    private bool isMoving = false;

    public void Init(WorldGenerator worldGen, int startNodeId, UIManager uiManager)
    {
        world = worldGen;
        currentNodeId = startNodeId;
        ui = uiManager;
        ui.player = this;
        transform.position = Vector3.zero;
        if (skillDB == null) skillDB = FindObjectOfType<SkillDatabase>();
        // learn default skill
        var s = skillDB?.GetSkillById("pierce");
        if (s != null) learnedSkills.Add(s);
    }

    void Update()
    {
        if (ui == null) return;
        if (!isMoving)
        {
            // movement input 1..9 as before
            for (int i = 0; i < 9; i++)
            {
                if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
                {
                    var nlist = world.GetNode(currentNodeId).neighbors;
                    if (i < nlist.Count)
                    {
                        int neighborId = nlist[i];
                        StartCoroutine(MoveToNodeRoutine(neighborId));
                    }
                }
            }
            if (Input.GetKeyDown(KeyCode.I))
            {
                InteractWithCurrent();
            }
            if (Input.GetKeyDown(KeyCode.H))
            {
                stats.Heal(20);
                ui.DisplayMessage("Healed 20 HP.");
                ui.RefreshUI();
            }
            if (Input.GetKeyDown(KeyCode.S))
            {
                SaveToFile();
                ui.DisplayMessage("Saved player to disk.");
            }
            if (Input.GetKeyDown(KeyCode.L))
            {
                LoadFromFile();
                ui.RefreshUI();
                ui.DisplayMessage("Loaded player from disk.");
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                // open quick inventory display
                ui.DisplayInventory();
            }
        }
    }

    IEnumerator MoveToNodeRoutine(int targetNodeId)
    {
        if (isMoving) yield break;
        isMoving = true;
        ui.DisplayMessage($"Traveling to Node {targetNodeId}...");
        yield return new WaitForSeconds(travelTime);
        currentNodeId = targetNodeId;
        ui.DisplayMessage($"Arrived at Node {currentNodeId} ({world.GetNode(currentNodeId).GetDisplayName()}).");
        HandleArrivalEvents(world.GetNode(currentNodeId));
        ui.RefreshUI();
        isMoving = false;
    }

    void HandleArrivalEvents(Node node)
    {
        float roll = Random.value;
        if (node.structureType != null)
        {
            float chance = node.structureType.spawnRate;
            if (roll < chance && node.structureType.behavior == "SpawnEnemy")
            {
                var cm = FindObjectOfType<CombatManager>();
                if (cm != null)
                {
                    // build a simple enemy profile based on rarity
                    EnemyProfile ep = new EnemyProfile
                    {
                        id = $"enemy_{node.id}",
                        displayName = $"Wild {node.structureType.displayName} Beast",
                        hp = Mathf.Max(10, 30 - node.structureType.rarity / 2),
                        atk = Mathf.Max(3, 10 - node.structureType.rarity / 10),
                        def = 0,
                        expReward = Mathf.Clamp(10 + (100 - node.structureType.rarity) / 5, 5, 200)
                    };
                    cm.StartEncounter(this, ep, node);
                    return;
                }
            }
        }
        ui.DisplayMessage("No major events.");
    }

    public void InteractWithCurrent()
    {
        Node node = world.GetNode(currentNodeId);
        if (node == null) return;
        // attempt to find a behavior on the node visual
        if (node.visual != null)
        {
            var behaviors = node.visual.GetComponents<MonoBehaviour>();
            foreach (var b in behaviors)
            {
                if (b is IStructureBehavior sb)
                {
                    sb.OnInteract(this, node);
                    return;
                }
            }
        }

        // fallback: behavior from config
        var st = node.structureType;
        if (st != null)
        {
            if (st.behavior == "Loot")
            {
                var db = FindObjectOfType<LootTableDatabase>();
                var item = db.PickFromLootTable(st.lootTableId);
                if (item != null)
                {
                    inventory.AddItem(item);
                    ui.DisplayMessage($"Found: {item.name}");
                    node.visited = true;
                }
            }
            else if (st.behavior == "Heal")
            {
                stats.Heal(st.healAmount);
                ui.DisplayMessage($"Healed {st.healAmount} HP.");
                node.visited = true;
            }
            else
            {
                ui.DisplayMessage("Nothing interesting occurred.");
            }
        }
        else ui.DisplayMessage("There is nothing here.");
        ui.RefreshUI();
    }

    public void SaveToFile()
    {
        var save = new PlayerSaveData();
        save.level = stats.level;
        save.exp = stats.exp;
        save.hp = stats.hp;
        save.mp = stats.mp;
        save.maxHP = stats.maxHP;
        save.maxMP = stats.maxMP;
        save.strength = stats.strength;
        save.agility = stats.agility;
        save.vitality = stats.vitality;
        save.intelligence = stats.intelligence;
        save.perception = stats.perception;
        save.currentNodeId = currentNodeId;
        save.inventoryItemIds = new List<string>();
        foreach (var it in inventory.items) save.inventoryItemIds.Add(it.id);
        string json = JsonUtility.ToJson(save, true);
        string path = System.IO.Path.Combine(Application.persistentDataPath, "playersave.json");
        System.IO.File.WriteAllText(path, json);
        Debug.Log("Saved player to " + path);
    }

    public void LoadFromFile()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "playersave.json");
        if (!System.IO.File.Exists(path)) { ui.DisplayMessage("No save file found."); return; }
        string json = System.IO.File.ReadAllText(path);
        var save = JsonUtility.FromJson<PlayerSaveData>(json);
        stats.level = save.level;
        stats.exp = save.exp;
        stats.hp = save.hp;
        stats.mp = save.mp;
        stats.maxHP = save.maxHP;
        stats.maxMP = save.maxMP;
        stats.strength = save.strength;
        stats.agility = save.agility;
        stats.vitality = save.vitality;
        stats.intelligence = save.intelligence;
        stats.perception = save.perception;
        currentNodeId = save.currentNodeId;
        inventory.items.Clear();
        var db = FindObjectOfType<LootTableDatabase>();
        if (save.inventoryItemIds != null)
        {
            foreach (var id in save.inventoryItemIds)
            {
                var it = db?.GetItemById(id);
                if (it != null) inventory.AddItem(it);
            }
        }
    }
}
