namespace Patente.Datos
{
    public class PatenteDatos
    {
        private List<(string Patente, string Modelo, bool TieneDeuda)> _tablaPatentes = new List<(string Patente, string Modelo, bool TieneDeuda)>
        {
            ("AA123BB", "Toyota Corolla", true),
            ("AC456DE", "Ford Fiesta", false),
            ("AD789FG", "Volkswagen Gol", true)
        };

        public (string Patente, string Modelo, bool TieneDeuda)? BuscarPorPatente(string patente)
        {
            var resultado = _tablaPatentes.FirstOrDefault(p => p.Patente == patente);
            if (resultado.Patente == null) return null;
            return resultado;
        }
    }
}
