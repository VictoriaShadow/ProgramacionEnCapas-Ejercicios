using IdEmpleados.Datos;

namespace IdEmpleado.Negocio
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Puesto { get; set; }
        public string Departamento { get; set; }
    }

    public class EmpleadoNegocio
    {
        private IdEmpleadoDatos _datos = new IdEmpleadoDatos();

        public Empleado ObtenerEmpleado(int id)
        {
            if (id < 100 || id > 999)
                return null;

            var resultado = _datos.BuscarPorId(id);

            if (resultado == null)
                return null;

            return new Empleado
            {
                Id = resultado.Value.Id,
                Nombre = resultado.Value.Nombre,
                Puesto = resultado.Value.Puesto,
                Departamento = resultado.Value.Departamento
            };
        }
    }
}
