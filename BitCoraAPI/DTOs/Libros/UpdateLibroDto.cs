namespace BitCoraAPI.DTOs.Libros
{
    public class UpdateLibroDto
    {
        public string Titulo { get; set; } = "";

        public string Autor { get; set; } = "";

        public string Editorial { get; set; } = "";

        public string Sinopsis { get; set; } = "";

        public string ISBN { get; set; } = "";

        public int Anio { get; set; }

        public int Stock { get; set; }

        public bool Estado { get; set; }
        public string? CategoriaId { get; set; }

        public IFormFile? Imagen { get; set; }
    }
}
