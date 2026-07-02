namespace BitCoraAPI.DTOs.Libros
{
    public class LibroDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = "";

        public string Autor { get; set; } = "";

        public string Editorial { get; set; } = "";

        public string Sinopsis { get; set; } = "";

        public string ISBN { get; set; } = "";

        public int Anio { get; set; }

        public int Stock { get; set; }

        public string? UrlImagen { get; set; }
        public bool Estado { get; set; }
        public double PromedioEstrellas { get; set; }

        public int CantidadResenas { get; set; }
        public int? CategoriaId { get; set; }

        public string Categoria { get; set; } = "";
    }
}
