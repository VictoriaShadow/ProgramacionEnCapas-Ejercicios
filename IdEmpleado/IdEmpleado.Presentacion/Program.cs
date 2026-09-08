using IdEmpleado.Negocio;
using System;

public class Program
{
    public static void Main()
    {
        Console.Write("Ingrese ID de empleado: ");
        int id = int.Parse(Console.ReadLine());

        EmpleadoNegocio negocio = new EmpleadoNegocio();

        Empleado empleado = negocio.ObtenerEmpleado(id);

        if (empleado != null)
            Console.WriteLine($"Encontrado: {empleado.Nombre}, {empleado.Puesto}, {empleado.Departamento}");
        else
            Console.WriteLine("No existe.");
    }
}