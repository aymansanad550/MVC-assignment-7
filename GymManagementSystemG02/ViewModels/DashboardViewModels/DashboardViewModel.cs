namespace GymManagementSystemG02.ViewModels.DashboardViewModels
{
    /// <summary>Session 07 - Analytics. Every number here is counted in the database, not in the view.</summary>
    public class DashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public int Members { get; set; }
        public int Trainers { get; set; }
        public int Sessions { get; set; }
        public int Plans { get; set; }
        public int Memberships { get; set; }
        public int ActiveMemberships { get; set; }

        public int UpcomingSessions { get; set; }
        public int OngoingSessions { get; set; }
        public int CompletedSessions { get; set; }

        /// <summary>Active members out of all members, as a percentage for the coverage ring.</summary>
        public int CoveragePercent { get; set; }
    }
}
