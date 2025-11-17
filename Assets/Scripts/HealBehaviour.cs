using UnityEngine;

public class HealBehavior : MonoBehaviour, IStructureBehavior
{
    public void OnInteract(PlayerController player, Node node)
    {
        int amt = node.structureType != null ? node.structureType.healAmount : 20;
        player.stats.Heal(amt);
        player.ui.DisplayMessage($"Healed {amt} HP at {node.GetDisplayName()}.");
        node.visited = true;
        player.ui.RefreshUI();
    }
}
