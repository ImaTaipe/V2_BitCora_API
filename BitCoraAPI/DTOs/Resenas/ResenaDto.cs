namespace BitCoraAPI.DTOs.Resenas
{
    public class ResenaDto
    {
        public int Id { get; set; }

        public int LibroId { get; set; }

        public string Libro { get; set; } = string.Empty;

        public int UsuarioId { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string Comentario { get; set; } = string.Empty;

        public int Estrellas { get; set; }

        public DateTime Fecha { get; set; }
    }
}