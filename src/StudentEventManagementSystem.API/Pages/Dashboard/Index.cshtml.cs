using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.API.Pages.Dashboard
{
    public class IndexModel : PageModel
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IEventService _eventService;

        public IndexModel(IStatisticsService statisticsService, IEventService eventService)
        {
            _statisticsService = statisticsService;
            _eventService = eventService;
        }

        public int TotalEvents { get; set; }
        public int TotalStudents { get; set; }
        public int TotalRegistrations { get; set; }
        public int TotalFeedback { get; set; }
        public List<Event> UpcomingEvents { get; set; } = new();

        public async Task OnGetAsync()
        {
            TotalEvents = await _statisticsService.GetTotalEventsAsync();
            TotalStudents = await _statisticsService.GetTotalStudentsAsync();
            TotalRegistrations = await _statisticsService.GetTotalRegistrationsAsync();
            TotalFeedback = await _statisticsService.GetTotalFeedbackAsync();
            
            var allEvents = await _eventService.GetAllEventsAsync();
            UpcomingEvents = allEvents.Where(e => e.EventDate >= DateTime.UtcNow).OrderBy(e => e.EventDate).ToList();
        }
    }
}
