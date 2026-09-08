using System.Linq;

namespace IdEmpleados.Datos
{
    public class IdEmpleadoDatos
    {
        private List<(int Id, string Nombre, string Puesto, string Departamento)> _tablaEmpleados =
            new List<(int Id, string Nombre, string Puesto, string Departamento)>
        {
            (501, "Juan Pérez", "Analista", "Recursos Humanos"),
            (502, "María Gómez", "Gerente", "Administración"),
            (503, "Carlos López", "Desarrollador", "Sistemas")
        };

        public (int Id, string Nombre, string Puesto, string Departamento)? BuscarPorId(int id)
        {
            var resultado = _tablaEmpleados.FirstOrDefault(e => e.Id == id);

            if (resultado.Id == 0) return null;

            return resultado;
        }
    }
}
