using UnityEngine;

public class SpawnEnemyBehavior : MonoBehaviour, IStructureBehavior
{
    public EnemyProfile enemyProfile; // assign a generic enemy profile asset / scriptable or just configure in inspector

    public void OnInteract(PlayerController player, Node node)
    {
        // start combat via CombatManager
        var cm = FindObjectOfType<CombatManager>();
        if (cm == null) { player.ui.DisplayMessage("No CombatManager present."); return; }
        cm.StartEncounter(player, enemyProfile, node);
        node.visited = true;
    }
}
