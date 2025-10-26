using UnityEngine;
public class Personaje
{
    public string Nombre;
    public int Edad;
    public string Rol;
    public float Afinidad;

    public Personaje(string nombre, int edad, string rol, float afinidad = 0f)
    {
        Nombre = nombre;
        Edad = edad;
        Rol = rol;
        Afinidad = afinidad;
    }

    public override string ToString()
    {
        return Nombre;
    }
}
