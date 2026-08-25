using System;
using Legajo.Negocio;
using LegajoClase = Legajo.Negocio.Legajo;

public class Program
{
    public static void Main()
    {
        Console.Write("Ingrese nro de Legajo: ");
        string leg = Console.ReadLine();

        int legajo = int.Parse(leg);

        PersonaLegajo negocio = new PersonaLegajo();


        LegajoClase persona = negocio.ObtenerPersona(legajo);

        if (persona != null)
            Console.WriteLine($"Encontrado: {persona.Nombre}, {persona.Condicion}");
        else
            Console.WriteLine("No existe.");
    }
}