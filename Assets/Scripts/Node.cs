using System.Collections.Generic;
using UnityEngine;

public class Node<T> 
{
    private T value;
    private List<Node<T>> neighbors = new();

    public Node(T _value) => value = _value;

    //-> Conectar unidireccional
    public void Connect(Node<T> node)
    {
        if(!neighbors.Contains(node))
            neighbors.Add(node);
    }
    //-> Desconectar bidireccional!!!
    public void Disconnect(Node<T> node)
    {
        neighbors.Remove(node);
        node.neighbors.Remove(this);
    }
    public T Value => value;
    public List<Node<T>> Neighbors => neighbors;

}
