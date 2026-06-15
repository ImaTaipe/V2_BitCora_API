namespace BitCoraAPI.DTOs.Dashboard
{
    public class DashboardAdminDto
    {
        public int TotalLibros { get; set; }

        public int TotalUsuarios { get; set; }

        public int PrestamosActivos { get; set; }

        public decimal MultasRecaudadas { get; set; }

        public int MultasPendientes { get; set; }

        public int PrestamosVencidos { get; set; }

        public int LibrosSinStock { get; set; }

        public decimal MontoPendienteMultas { get; set; }

        public List<string> TopLibros { get; set; } = [];

        public List<string> UsuariosSancionados { get; set; } = [];
    }
}
