using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Core.Interfaces
{
    public interface IEventService
    {
        /// <summary>
        /// Returns a paginated list of upcoming events (EventDate in the future),
        /// ordered by the soonest event first.
        /// </summary>
        Task<PagedResultDto<EventResponseDto>> GetUpcomingEventsAsync(int pageNumber, int pageSize);

        Task<EventResponseDto> GetByIdAsync(int eventId);

        Task<EventResponseDto> CreateAsync(CreateEventDto dto);

        Task<EventResponseDto> UpdateAsync(int eventId, UpdateEventDto dto);

        Task DeleteAsync(int eventId);

        /// <summary>
        /// Searches events whose Title or Venue contains the given query (case-insensitive).
        /// </summary>
        Task<IEnumerable<EventResponseDto>> SearchAsync(string query);

        /// <summary>
        /// Filters/sorts events, optionally by venue, and sorts by "date" or "venue".
        /// </summary>
        Task<IEnumerable<EventResponseDto>> FilterAsync(string? sort, string? venue);

        // UI helper methods
        Task<List<Event>> GetAllEventsAsync();
        Task<Event?> GetEventByIdAsync(int id);
        Task CreateEventAsync(CreateEventDto dto);
        Task UpdateEventAsync(int id, UpdateEventDto dto);
        Task DeleteEventAsync(int id);
    }
}
