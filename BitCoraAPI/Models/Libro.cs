namespace BitCoraAPI.Models
{
    public class Libro
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Autor { get; set; } = string.Empty;

        public string Editorial { get; set; } = string.Empty;

        public string Sinopsis { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public int Anio { get; set; }

        public int Stock { get; set; }

        public string? UrlImagen { get; set; }
        public int? CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        public bool Estado { get; set; }

        public DateTime FechaCreacion { get; set; }

        public ICollection<Prestamo>? Prestamos { get; set; }

        public ICollection<Resena>? Resenas { get; set; }
    }
}
