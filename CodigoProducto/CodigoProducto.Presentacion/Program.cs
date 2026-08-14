using System;
using CodigoProducto.Negocio;

public class Program
{
    public static void Main()
    {
        Console.Write("Ingrese código de producto: ");
        string codigo = Console.ReadLine();

        ProductoNegocio negocio = new ProductoNegocio();

        Producto producto = negocio.ObtenerProducto(codigo);

        if (producto != null)
            Console.WriteLine($"Encontrado: {producto.Nombre}, {producto.Precio}");
        else
            Console.WriteLine("No existe.");
    }
}