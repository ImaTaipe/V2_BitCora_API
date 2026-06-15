namespace BitCoraAPI.DTOs.Resenas
{
    public class CreateResenaDto
    {
        public int LibroId { get; set; }

        public string Comentario { get; set; } = string.Empty;

        public int Estrellas { get; set; }
    }
}