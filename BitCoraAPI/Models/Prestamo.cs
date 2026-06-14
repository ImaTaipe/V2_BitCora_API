namespace BitCoraAPI.Models
{
    public class Prestamo
    {
        public int Id { get; set; }

        public int LibroId { get; set; }

        public Libro? Libro { get; set; }

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public DateTime FechaPrestamo { get; set; }

        public DateTime FechaDevolucionMaxima { get; set; }

        public DateTime? FechaEntregaReal { get; set; }

        public string Estado { get; set; } = string.Empty;

        public DateTime FechaCreacion { get; set; }

        public ICollection<Multa>? Multas { get; set; }
    }
}
