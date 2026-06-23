using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Infrastructure.Data;

namespace StudentEventManagementSystem.Infrastructure.Services
{
    public class StatisticsService : IStatisticsService
    {
        private readonly AppDbContext _context;

        public StatisticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalEventsAsync()
        {
            return await _context.Events.CountAsync();
        }

        public async Task<int> GetTotalStudentsAsync()
        {
            return await _context.Students.CountAsync();
        }

        public async Task<int> GetTotalRegistrationsAsync()
        {
            return await _context.Registrations.CountAsync();
        }

        public async Task<int> GetTotalFeedbackAsync()
        {
            return await _context.Feedbacks.CountAsync();
        }

        public async Task<int> GetUpcomingEventsCountAsync()
        {
            return await _context.Events.CountAsync(e => e.EventDate >= DateTime.UtcNow);
        }
    }
}
