using UnityEngine;

public class LootBehavior : MonoBehaviour, IStructureBehavior
{
    public LootTableDatabase lootDB;

    public void OnInteract(PlayerController player, Node node)
    {
        var st = node.structureType;
        if (st == null || string.IsNullOrEmpty(st.lootTableId)) {
            player.ui.DisplayMessage("Nothing to loot.");
            return;
        }
        if (lootDB == null) lootDB = FindObjectOfType<LootTableDatabase>();
        var item = lootDB.PickFromLootTable(st.lootTableId);
        if (item != null)
        {
            player.inventory.AddItem(item);
            player.ui.DisplayMessage($"Found: {item.name}");
        }
        else player.ui.DisplayMessage("No loot found.");
        node.visited = true;
    }
}
