using System.Net;

namespace Legajo.Datos
{
    public class LegajoDatos
    {
        private List<(int NroLegajo, string Nombre, string Condicion)> _tablaLegajos = new List<(int Legajo, string Nombre, string Condicion)>
        {
            (10055, "Ruben", "Aprobado"),
            (10112, "Ricardo","Aprobado"),
            (10091, "Patricia", "Desaprobado"),
            (10091, "Patricia", "Desaprobado")
        };

        public (int NroLegajo, string Nombre, string Condicion)? BuscarPorNro(int legajo)
        {
            var resultado = _tablaLegajos.FirstOrDefault(p => p.NroLegajo == legajo);
            if (resultado.NroLegajo == null) return null;
            return resultado;
        }
    }
}
