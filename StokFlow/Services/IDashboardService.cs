using StokFlow.ViewModels.Home;

namespace StokFlow.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardAsync();
}
