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
        public List<string> MesesPrestamos { get; set; } = [];

        public List<int> PrestamosPorMes { get; set; } = [];

        public List<string> TopLibrosLabels { get; set; } = [];

        public List<int> TopLibrosCantidad { get; set; } = [];

        public int LibrosDisponibles { get; set; }

        public int LibrosPrestados { get; set; }
        public List<string> UsuariosSancionadosLabels { get; set; } = [];

        public List<int> UsuariosSancionadosCantidad { get; set; } = [];
    }
}
