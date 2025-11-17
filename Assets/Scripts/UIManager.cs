using UnityEngine;
using TMPro;
using System.Text;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI mainText;
    public TextMeshProUGUI statsText;
    public TextMeshProUGUI messageText;
    [HideInInspector] public PlayerController player;
    WorldGenerator world;

    float messageTimer = 0f;
    float messageDuration = 3f;

    void Start()
    {
        world = FindObjectOfType<WorldGenerator>();
        RefreshUI();
    }

    void Update()
    {
        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f) messageText.text = "";
        }
    }

    public void RefreshUI()
    {
        if (player == null || world == null) { if (mainText != null) mainText.text = "Loading..."; return; }
        var node = world.GetNode(player.currentNodeId);
        var sb = new StringBuilder();
        sb.AppendLine($"You are at: {node.GetDisplayName()} (Node {node.id})");
        sb.AppendLine();
        sb.AppendLine($"Description: {node.GetDescription()}");
        sb.AppendLine();
        sb.AppendLine("Connected routes:");
        for (int i = 0; i < node.neighbors.Count; i++)
        {
            var nnode = world.GetNode(node.neighbors[i]);
            sb.AppendLine($"[{i+1}] {nnode.GetDisplayName()} (Node {nnode.id})");
        }
        sb.AppendLine();
        sb.AppendLine("Controls: 1..9 travel | I interact | H heal | C inventory | S save | L load");
        if (mainText) mainText.text = sb.ToString();

        // stats
        var s = player.stats;
        var st = new StringBuilder();
        st.AppendLine($"Level: {s.level}  EXP: {s.exp}/{s.expToNext}");
        st.AppendLine($"HP: {s.hp}/{s.maxHP}  MP: {s.mp}/{s.maxMP}");
        st.AppendLine($"STR: {s.strength}  AGI: {s.agility}  VIT: {s.vitality}");
        st.AppendLine($"INT: {s.intelligence}  PER: {s.perception}");
        if (statsText) statsText.text = st.ToString();
    }

    public void DisplayMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            messageTimer = messageDuration;
        }
        Debug.Log(msg);
    }

    public void DisplayInventory()
    {
        if (player == null) return;
        var sb = new StringBuilder();
        sb.AppendLine("Inventory:");
        for (int i = 0; i < player.inventory.items.Count; i++)
        {
            var it = player.inventory.items[i];
            sb.AppendLine($"{i+1}. {it.name} ({it.type}) - {it.description}");
        }
        if (player.inventory.items.Count == 0) sb.AppendLine("(empty)");
        DisplayMessage(sb.ToString());
    }
}
