using GymManagementSystemG02.ViewModels.DashboardViewModels;

namespace GymManagementSystemG02.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<DashboardViewModel> GetDashboardAsync(string fullName, string userName, string role, CancellationToken ct = default);
    }
}
