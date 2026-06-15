using BitCoraAPI.DTOs.Dashboard;

namespace BitCoraAPI.Services
{
    public interface IDashboardService
    {
        Task<DashboardAdminDto>
            GetDashboardAdminAsync();

        Task<DashboardBibliotecarioDto>
            GetDashboardBibliotecarioAsync();
        Task<DashboardLectorDto>GetDashboardLectorAsync( int usuarioId);
    }
}