using System.Collections;
using UnityEngine;

[System.Serializable]
public class EnemyProfile
{
    public string id;
    public string displayName;
    public int hp;
    public int atk;
    public int def;
    public int expReward;
}

public class CombatManager : MonoBehaviour
{
    public UIManager ui;
    public bool inCombat = false;
    private PlayerController player;
    private EnemyProfile enemy;
    private Node nodeContext;

    void Start() { if (ui == null) ui = FindObjectOfType<UIManager>(); }

    public void StartEncounter(PlayerController p, EnemyProfile e, Node node)
    {
        if (inCombat) return;
        player = p;
        enemy = e;
        nodeContext = node;
        inCombat = true;
        ui.DisplayMessage($"Encounter started: {enemy.displayName} (HP {enemy.hp})");
        // show combat loop via coroutine
        StartCoroutine(CombatLoop());
    }

    IEnumerator CombatLoop()
    {
        while (inCombat)
        {
            // Player turn - simplistic: auto-attack or use first skill
            yield return new WaitForSeconds(0.5f);
            int dmg;
            if (player.learnedSkills != null && player.learnedSkills.Count > 0)
            {
                var sk = player.learnedSkills[0];
                // changed to use Skill.manaCost (matches Skill.cs)
                if (player.stats.mp >= sk.manaCost)
                {
                    dmg = sk.CalculateDamage(player.stats);
                    player.stats.mp -= sk.manaCost;
                    ui.DisplayMessage($"You used {sk.name} and dealt {dmg} damage.");
                }
                else
                {
                    dmg = Mathf.Max(1, player.stats.strength);
                    ui.DisplayMessage($"You attacked and dealt {dmg} damage.");
                }
            }
            else
            {
                dmg = Mathf.Max(1, player.stats.strength);
                ui.DisplayMessage($"You attacked and dealt {dmg} damage.");
            }
            enemy.hp -= dmg;
            if (enemy.hp <= 0)
            {
                ui.DisplayMessage($"Enemy defeated! Gained {enemy.expReward} EXP.");
                player.stats.GainExp(enemy.expReward);
                inCombat = false;
                player.ui.RefreshUI();
                yield break;
            }

            yield return new WaitForSeconds(0.5f);
            // Enemy turn
            int edmg = Mathf.Max(1, enemy.atk - player.stats.vitality / 4);
            player.stats.TakeDamage(edmg);
            ui.DisplayMessage($"Enemy dealt {edmg} damage to you. HP: {player.stats.hp}/{player.stats.maxHP}");
            if (player.stats.IsDead)
            {
                ui.DisplayMessage("You died in combat.");
                inCombat = false;
                yield break;
            }
            player.ui.RefreshUI();
            yield return new WaitForSeconds(0.4f);
        }
    }
}
