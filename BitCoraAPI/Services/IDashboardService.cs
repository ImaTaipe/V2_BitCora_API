using BitCoraAPI.DTOs.Dashboard;

namespace BitCoraAPI.Services
{
    public interface IDashboardService
    {
        Task<DashboardAdminDto>
            GetDashboardAdminAsync();

        Task<DashboardBibliotecarioDto>
            GetDashboardBibliotecarioAsync();
    }
}