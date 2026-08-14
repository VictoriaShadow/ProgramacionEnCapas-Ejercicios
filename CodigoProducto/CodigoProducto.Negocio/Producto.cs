using CodigoProducto.Datos;

namespace CodigoProducto.Negocio
{
    public class Producto
    {
        public string CodigoProducto { get; set; }
        public string Nombre { get; set; }
        public double Precio { get; set; }
    }

    public class ProductoNegocio
    {
        private ProductosDatos _datos = new ProductosDatos();

        public Producto ObtenerProducto(string codigo)
        {
            if (string.IsNullOrEmpty(codigo) || !codigo.StartsWith("PROD-")) return null;
            
            var resultado = _datos.BuscarPorCodigo(codigo);
            return new Producto
            {
                CodigoProducto = resultado.Value.Codigo,
                Nombre = resultado.Value.Nombre,
                Precio = resultado.Value.Precio
            };
        }
    }
}
