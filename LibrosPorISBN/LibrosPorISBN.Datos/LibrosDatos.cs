namespace LibrosPorISBN.Datos
{
    public class LibrosDatos
    {
        private List<(string Isbn, string Titulo, string Autor, string Disponibilidad)> _tablaLibros = new List<(string Isbn, string Titulo, string Autor, string Disponibilidad)>
        {
            ("LIB001", "Cien años de soledad", "Gabriel García Márquez", "Disponible" ),
            ("LIB002", "El principito", "Antoine de Saint-Exupéry", "Prestado" ),
            ("LIB003", "1984", "George Orwell", "Disponible")
        };

        public (string Isbn, string Titulo, string Autor, string Disponibilidad)? BuscarPorISBN(string isbn)
        {
            var resultado = _tablaLibros.FirstOrDefault(p => p.Isbn == isbn);
            if (resultado.Isbn == null) return null;
            return resultado;
        }
    }
}
