using UnityEngine;

public class GameManager : MonoBehaviour
{
    public RelationshipGraph relaciones = new();
    public VisualGraph visualGraph;

    void Start()
    {
        Personaje ana = new Personaje("Ana", 20, "Heroína");
        Personaje luis = new Personaje("Luis", 22, "Aliado");
        Personaje raul = new Personaje("Raúl", 28, "Enemigo");

        Node<Personaje> nAna = relaciones.AddNode(ana);
        Node<Personaje> nLuis = relaciones.AddNode(luis);
        Node<Personaje> nRaul = relaciones.AddNode(raul);

        relaciones.AgregarRelacion(nAna, nLuis, "Amistad");
        relaciones.AgregarRelacion(nAna, nRaul, "Rivalidad");
        relaciones.AgregarRelacion(nLuis, nRaul, "Neutralidad");

        relaciones.MostrarRelaciones(nAna);

        visualGraph.SetGraph(relaciones);
    }
}
