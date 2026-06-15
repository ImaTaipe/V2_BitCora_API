namespace BitCoraAPI.DTOs.Prestamos
{
    public class PrestamoDto
    {
        public int Id { get; set; }

        public int LibroId { get; set; }

        public string Libro { get; set; } = "";

        public int UsuarioId { get; set; }

        public string Usuario { get; set; } = "";

        public DateTime FechaPrestamo { get; set; }

        public DateTime FechaDevolucionMaxima { get; set; }

        public DateTime? FechaEntregaReal { get; set; }

        public string Estado { get; set; } = "";
        public string Alerta { get; set; } = "";
    }
}
