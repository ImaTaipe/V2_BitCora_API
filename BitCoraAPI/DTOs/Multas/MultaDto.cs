namespace BitCoraAPI.DTOs.Multas
{
    public class MultaDto
    {
        public int Id { get; set; }

        public int PrestamoId { get; set; }

        public int UsuarioId { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public int LibroId { get; set; }
        public string Libro { get; set; } = string.Empty;

        public decimal Monto { get; set; }

        public string Motivo { get; set; } = string.Empty;

        public string Estado { get; set; } = string.Empty;

        public DateTime FechaEmision { get; set; }
    }
}