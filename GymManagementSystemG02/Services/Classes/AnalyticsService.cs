using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Services.Interfaces;
using GymManagementSystemG02.ViewModels.DashboardViewModels;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Services.Classes
{
    /// <summary>
    /// Session 07 - Analytics module.
    /// The dashboard numbers come from CountAsync queries against the database, so they are
    /// always current. Nothing is counted in the view.
    /// </summary>
    public class AnalyticsService : IAnalyticsService
    {
        private readonly GymDbContext _dbContext;

        public AnalyticsService(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DashboardViewModel> GetDashboardAsync(string fullName, string userName, string role, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var members = await _dbContext.Members.CountAsync(ct);
            var trainers = await _dbContext.Trainers.CountAsync(ct);
            var sessions = await _dbContext.Sessions.CountAsync(ct);
            var plans = await _dbContext.Plans.CountAsync(ct);
            var memberships = await _dbContext.Memberships.CountAsync(ct);
            var activeMemberships = await _dbContext.Memberships.CountAsync(m => m.EndDate > now, ct);

            var upcoming = await _dbContext.Sessions.CountAsync(s => s.StartDate > now, ct);
            var ongoing = await _dbContext.Sessions.CountAsync(s => s.StartDate <= now && s.EndDate >= now, ct);
            var completed = await _dbContext.Sessions.CountAsync(s => s.EndDate < now, ct);

            return new DashboardViewModel
            {
                FullName = fullName,
                UserName = userName,
                Role = role,
                Members = members,
                Trainers = trainers,
                Sessions = sessions,
                Plans = plans,
                Memberships = memberships,
                ActiveMemberships = activeMemberships,
                UpcomingSessions = upcoming,
                OngoingSessions = ongoing,
                CompletedSessions = completed,
                CoveragePercent = members == 0 ? 0 : (int)Math.Round(activeMemberships * 100.0 / members)
            };
        }
    }
}
