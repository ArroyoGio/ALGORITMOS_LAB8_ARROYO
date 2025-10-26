using System.Collections.Generic;
using UnityEngine;

public class NonOrientedGraph<T>
{
    private List<Node<T>> nodes = new();
    //->Añadir y remover nodos/Vertices
    public Node<T> AddNode(T value)
    {
        Node<T> newNode = new(value);
        nodes.Add(newNode);
        
        return newNode;
    }
    public void RemoveNode(Node<T> node)
    {
        if (!nodes.Contains(node) || Count == 0) return;

        nodes.Remove(node);

        foreach (Node<T> other in nodes)
        {
            other.Disconnect(node);
        }
    }

    //->Añadir y quitar Aristas/Edges
    public void AddEdge(Node<T> a , Node<T> b)
    {
        a.Connect(b);
        b.Connect(a);
    }
    public void RemoveEdge(Node<T> a , Node<T> b)
    {
        a.Disconnect(b);
    }

    //->Representacionde  Lista de adyacencia , Matriz de adyacencia

    public void PrintAdjacencyList()
    {
        if (nodes.Count == 0) return;
        Debug.Log("LISTA DE ADYACENCIA");
        for (int i = 0; i < Count; i++)
        {
            string context = "Nro." + i + "[" + nodes[i].Value.ToString() + "]=>";

            string printNeighbors = " {  ";
            for (int j = 0; j < nodes[i].Neighbors.Count; j++)
            {
                printNeighbors += nodes[i].Neighbors[j].Value.ToString();
                printNeighbors += (j < nodes[i].Neighbors.Count-1) ? " ->" : " ";
            }
            printNeighbors += " }";
            Debug.Log(context +printNeighbors);
        }
    }
    public void PrintAdjacencyMatrix()
    {
        Debug.Log("MATRIZ DE ADYACENCIA");

        string context = "   ";
        for (int i = 0; i < Count; i++)
        {
            context += i + "     ";
        }
        for (int i = 0; i < Count; i++)
        {
            context += "\n" + i + "   ";
            for(int j = 0; j < Count; j++)
            {
                context += nodes[i].Neighbors.Contains(nodes[j]) ? "  1  " : "  0  ";
            }
        }
        Debug.Log(context);
    }


    public int Count => nodes.Count;
    public List<Node<T>> Nodes => nodes;
}
