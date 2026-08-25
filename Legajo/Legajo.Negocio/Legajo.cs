using Legajo.Datos;

namespace Legajo.Negocio
{
    public class Legajo
    {
        public int NroLegajo { get; set; }
        public string Nombre { get; set; }
        public string Condicion { get; set; }
    }
    public class PersonaLegajo
    {
        private LegajoDatos _datos = new LegajoDatos();

        public Legajo ObtenerPersona(int legajo)
        {
            string leg = legajo.ToString();

            if (string.IsNullOrEmpty(leg)) return null;

            var resultado = _datos.BuscarPorNro(legajo);

            if (resultado == null) return null;

            return new Legajo
            {
                NroLegajo = resultado.Value.NroLegajo,
                Nombre = resultado.Value.Nombre,
                Condicion = resultado.Value.Condicion
            };
        }
    }
}
