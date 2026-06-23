namespace StudentEventManagementSystem.Core.Interfaces
{
    public interface IStatisticsService
    {
        Task<int> GetTotalEventsAsync();
        Task<int> GetTotalStudentsAsync();
        Task<int> GetTotalRegistrationsAsync();
        Task<int> GetTotalFeedbackAsync();
        Task<int> GetUpcomingEventsCountAsync();
    }
}
