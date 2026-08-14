namespace CodigoProducto.Datos
{
    public class ProductosDatos
    {
        private List<(string Codigo, string Nombre, double Precio)> _tablaProductos = new List<(string Codigo, string Nombre, double Precio)>
        {
            ("PROD-001", "Remera", 15000),
            ("PROD-002", "Zapatillas", 45000),
            ("PROD-003", "Mochila", 30000)
        };

        public (string Codigo, string Nombre, double Precio)? BuscarPorCodigo(string codigo)
        {       
           var resultado = _tablaProductos.FirstOrDefault(p => p.Codigo == codigo);
            if (resultado.Codigo == null) return null;
            return resultado;
        }
    }
}
