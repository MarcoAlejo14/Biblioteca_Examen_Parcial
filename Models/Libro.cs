namespace EP_Bliblioteca.Models
{
    public class Libro
    {
        public int ID { get; set; }
        public string Titulo { get; set; }
        public int Publicacion { get; set; }
        public int IdAutor { get; set; }
        public int IdCategoria { get; set; }

        public string? NombreAutor { get; set; }
        public string? NombreCategoria { get; set; }
    }
}
