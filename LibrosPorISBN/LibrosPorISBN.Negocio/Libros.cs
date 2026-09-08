using LibrosPorISBN.Datos;

namespace LibrosPorISBN.Negocio
{
    public class Libros
    {
        public string Isbn { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Disponibilidad { get; set; }
    }

    public class LibrosNegocio
    {
        private LibrosDatos _datos = new LibrosDatos();

        public Libros ObtenerLibro(string isbn) {
            if (string.IsNullOrWhiteSpace(isbn)) return null;

            var resultado = _datos.BuscarPorISBN(isbn);

            if (resultado == null) return null;

            return new Libros {
                Isbn = resultado.Value.Isbn,
                Titulo = resultado.Value.Titulo,
                Autor = resultado.Value.Autor,
                Disponibilidad = resultado.Value.Disponibilidad
            };
        }
    }
}
