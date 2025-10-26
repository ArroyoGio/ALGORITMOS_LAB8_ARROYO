using System.Collections.Generic;
using UnityEngine;

public class VisualGraph : MonoBehaviour
{
    public GameObject nodePrefab;
    public GameObject connectionPrefab;

    [SerializeField] private float nodeRadius = 3f; 

    private readonly List<VisualNode> visualNodes = new();
    private readonly List<VisualConnection> connections = new();
    void Start()
    {
        
    }
    public void SetGraph<T>(NonOrientedGraph<T> graph)
    {
        ClearVisuals();

        if (graph == null || graph.Count == 0)
        {
            Debug.LogWarning(" El grafo está vacío o es nulo.");
            return;
        }

        float angleStep = 360f / graph.Count;
        for (int i = 0; i < graph.Count; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 pos = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * nodeRadius;

            VisualNode visualNode = Instantiate(nodePrefab, pos, Quaternion.identity, transform).GetComponent<VisualNode>();
            visualNode.Initialize<T>(graph.Nodes[i].Value.ToString());
            visualNodes.Add(visualNode);
        }

        for (int i = 0; i < graph.Count; i++)
        {
            Node<T> node = graph.Nodes[i];
            foreach (Node<T> neighbor in node.Neighbors)
            {
                int neighborIndex = graph.Nodes.IndexOf(neighbor);

                if (neighborIndex > i)
                {
                    VisualConnection connection = Instantiate(connectionPrefab,transform).GetComponent<VisualConnection>();
                    connection.Initialize(visualNodes[i], visualNodes[neighborIndex]);
                    connections.Add(connection);
                }
            }
        }
    }

    public void ClearVisuals()
    {
        foreach (Transform child in transform)
            DestroyImmediate(child.gameObject);

        visualNodes.Clear();
        connections.Clear();
    }

    private void Update()
    {
        foreach (var c in connections)
            c.UpdateLine();
    }
}
