namespace BitCoraAPI.DTOs.Dashboard
{
    public class DashboardBibliotecarioDto
    {
        public int StockTotal { get; set; }

        public int PrestamosHoy { get; set; }

        public int DevolucionesPendientes { get; set; }

        public int MultasPendientes { get; set; }

        public int PrestamosVencidos { get; set; }

        public int LibrosSinStock { get; set; }

        public List<string> TopLibros { get; set; } = [];
    }
}
