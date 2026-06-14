namespace BitCoraAPI.Models
{
    public class Resena
    {
        public int Id { get; set; }

        public int LibroId { get; set; }

        public Libro? Libro { get; set; }

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public string Comentario { get; set; } = string.Empty;

        public int Estrellas { get; set; }

        public DateTime Fecha { get; set; }
    }
}
