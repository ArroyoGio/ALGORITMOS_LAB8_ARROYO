using System.Collections.Generic;
using UnityEngine;

public class RelationshipGraph : NonOrientedGraph<Personaje>
{
    private Dictionary<(Node<Personaje>, Node<Personaje>), string> relaciones = new();

    public void AgregarRelacion(Node<Personaje> a, Node<Personaje> b, string tipoRelacion)
    {
        AddEdge(a, b);
        relaciones[(a, b)] = tipoRelacion;
        relaciones[(b, a)] = tipoRelacion;
    }

    public void MostrarRelaciones(Node<Personaje> personaje)
    {
        Debug.Log($"Relaciones de {personaje.Value.Nombre}:");

        foreach (Node<Personaje> vecino in personaje.Neighbors)
        {
            if (relaciones.TryGetValue((personaje, vecino), out string tipo))
                Debug.Log($" - {vecino.Value.Nombre}: {tipo}");
            else
                Debug.Log($" - {vecino.Value.Nombre}: (sin tipo registrado)");
        }
    }
}
