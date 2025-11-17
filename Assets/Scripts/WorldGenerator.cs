using System;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("Gen")]
    public int nodeCount = 12;
    public float radius = 10f;
    public int minConnectionsPerNode = 1;
    public int maxConnectionsPerNode = 3;

    [Header("References")]
    public StructureDataLoader dataLoader;
    public PlayerController playerPrefab;
    public UIManager uiManager;

    [Header("Visualization")]
    public GameObject nodePrefab; // optional prefab to show nodes in scene
    public bool showGizmos = true;
    public Color gizmoColor = Color.cyan;

    public List<Node> nodes = new List<Node>();
    private System.Random rnd = new System.Random();

    void Start()
    {
        if (dataLoader == null) dataLoader = FindObjectOfType<StructureDataLoader>();
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();

        GenerateGraph();
        SpawnVisualNodes();
        SpawnPlayerAtCenter();
        uiManager.RefreshUI();
    }

    void GenerateGraph()
    {
        nodes.Clear();
        Node center = new Node(0, Vector2.zero);
        center.structureType = dataLoader.PickRandomByRarity(rnd);
        center.isCenter = true;
        nodes.Add(center);

        for (int i = 1; i < nodeCount; i++)
        {
            Vector2 pos = RandomPointInCircle(radius);
            Node n = new Node(i, pos);
            n.structureType = dataLoader.PickRandomByRarity(rnd);
            nodes.Add(n);
        }

        HashSet<int> connected = new HashSet<int> { 0 };
        List<int> unconnected = new List<int>();
        for (int i = 1; i < nodes.Count; i++) unconnected.Add(i);

        while (unconnected.Count > 0)
        {
            int u = unconnected[rnd.Next(unconnected.Count)];
            float bestDist = float.MaxValue;
            int bestIdx = -1;
            foreach (int c in connected)
            {
                float d = Vector2.SqrMagnitude(nodes[c].position - nodes[u].position);
                if (d < bestDist) { bestDist = d; bestIdx = c; }
            }
            ConnectNodes(bestIdx, u);
            connected.Add(u);
            unconnected.Remove(u);
        }

        for (int i = 0; i < nodes.Count; i++)
        {
            int extras = rnd.Next(minConnectionsPerNode, maxConnectionsPerNode + 1);
            while (nodes[i].neighbors.Count < extras)
            {
                int target = rnd.Next(nodes.Count);
                if (target == i) continue;
                ConnectNodes(i, target);
            }
        }
    }

    void ConnectNodes(int a, int b)
    {
        if (!nodes[a].neighbors.Contains(b)) nodes[a].neighbors.Add(b);
        if (!nodes[b].neighbors.Contains(a)) nodes[b].neighbors.Add(a);
    }

    Vector2 RandomPointInCircle(float r)
    {
        float t = (float)(rnd.NextDouble() * Math.PI * 2.0);
        float u = (float)rnd.NextDouble() + (float)rnd.NextDouble();
        float rad = (u > 1) ? 2 - u : u;
        return new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * rad * r;
    }

    void SpawnVisualNodes()
    {
        if (nodePrefab == null) return;
        foreach (var n in nodes)
        {
            GameObject go = Instantiate(nodePrefab, new Vector3(n.position.x, n.position.y, 0f), Quaternion.identity, transform);
            go.name = $"Node_{n.id}_{n.structureType?.id}";
            // attempt to color if prefab has SpriteRenderer
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null && n.structureType != null) sr.color = n.structureType.GetColor();
            // store a reference
            n.visual = go;
        }
    }

    void SpawnPlayerAtCenter()
    {
        if (playerPrefab != null)
        {
            var p = Instantiate(playerPrefab);
            p.Init(this, 0, uiManager);
        }
        else
        {
            var go = new GameObject("PlayerController");
            var pc = go.AddComponent<PlayerController>();
            pc.Init(this, 0, uiManager);
        }
    }

    public Node GetNode(int id) => nodes.Find(n => n.id == id);

    public void SaveWorldState()
    {
        // optionally implement node state persistence (visited, cleared, etc)
        var ws = new WorldSaveData();
        ws.nodes = new List<NodeSaveData>();
        foreach (var n in nodes)
        {
            ws.nodes.Add(new NodeSaveData { id = n.id, visited = n.visited });
        }
        string json = JsonUtility.ToJson(ws, true);
        string path = System.IO.Path.Combine(Application.persistentDataPath, "worldsave.json");
        System.IO.File.WriteAllText(path, json);
        Debug.Log("Saved world to " + path);
    }

    public void LoadWorldState()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "worldsave.json");
        if (!System.IO.File.Exists(path)) return;
        string json = System.IO.File.ReadAllText(path);
        var ws = JsonUtility.FromJson<WorldSaveData>(json);
        foreach (var ns in ws.nodes)
        {
            var node = GetNode(ns.id);
            if (node != null) node.visited = ns.visited;
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmos || nodes == null) return;
        Gizmos.color = gizmoColor;
        foreach (var n in nodes)
        {
            Gizmos.DrawSphere(new Vector3(n.position.x, n.position.y, 0f), 0.2f);
            foreach (var nb in n.neighbors)
            {
                var p = GetNode(nb);
                if (p != null)
                    Gizmos.DrawLine(new Vector3(n.position.x, n.position.y, 0f), new Vector3(p.position.x, p.position.y, 0f));
            }
        }
    }
}

[Serializable]
public class Node
{
    public int id;
    public Vector2 position;
    public List<int> neighbors = new List<int>();
    public StructureType structureType;
    public bool isCenter = false;
    public bool visited = false;
    public GameObject visual; // optional linked prefab

    public Node(int id, Vector2 pos) { this.id = id; this.position = pos; }

    public string GetDisplayName() => structureType != null ? structureType.displayName : $"Node {id}";
    public string GetDescription() => structureType != null ? structureType.description : "";
}

[Serializable]
public class NodeSaveData { public int id; public bool visited; }
[Serializable]
public class WorldSaveData { public List<NodeSaveData> nodes; }
