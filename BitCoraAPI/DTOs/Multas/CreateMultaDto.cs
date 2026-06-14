namespace BitCoraAPI.DTOs.Multas
{
    public class CreateMultaDto
    {
        public int PrestamoId { get; set; }

        public int UsuarioId { get; set; }

        public decimal Monto { get; set; }

        public string Motivo { get; set; } = string.Empty;
    }
}