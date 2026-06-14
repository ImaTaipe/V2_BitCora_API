namespace BitCoraAPI.Models
{
    public class Multa
    {
        public int Id { get; set; }

        public int PrestamoId { get; set; }

        public Prestamo? Prestamo { get; set; }

        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        public decimal Monto { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public DateTime FechaEmision { get; set; }
    }
}
