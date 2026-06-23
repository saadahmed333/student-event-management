using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.Exceptions;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Infrastructure.Data;

namespace StudentEventManagementSystem.Infrastructure.Services
{
    public class EventService : IEventService
    {
        private readonly AppDbContext _context;

        public EventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<EventResponseDto>> GetUpcomingEventsAsync(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 200) pageSize = 10;

            var now = DateTime.UtcNow;

            var query = _context.Events
                .Where(e => e.EventDate >= now)
                .OrderBy(e => e.EventDate);

            var totalCount = await query.CountAsync();

            var events = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(e => e.Registrations)
                .Include(e => e.Feedbacks)
                .ToListAsync();

            return new PagedResultDto<EventResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                Items = events.Select(MapToDto)
            };
        }

        public async Task<EventResponseDto> GetByIdAsync(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .Include(e => e.Feedbacks)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null)
                throw new NotFoundException($"Event with id {eventId} was not found.");

            return MapToDto(ev);
        }

        public async Task<EventResponseDto> CreateAsync(CreateEventDto dto)
        {
            if (dto.EventDate <= DateTime.Now)
                throw new BadRequestException("EventDate must be a future date when creating a new event.");

            var ev = new Event
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                Venue = dto.Venue.Trim(),
                EventDate = dto.EventDate,
                Capacity = dto.Capacity,
                Category = dto.Category?.Trim() ?? string.Empty
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();

            return MapToDto(ev);
        }

        public async Task<EventResponseDto> UpdateAsync(int eventId, UpdateEventDto dto)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .Include(e => e.Feedbacks)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            if (ev == null)
                throw new NotFoundException($"Event with id {eventId} was not found.");

            // Capacity cannot be reduced below the number of students already registered.
            if (dto.Capacity < ev.Registrations.Count)
                throw new BadRequestException(
                    $"Capacity cannot be set to {dto.Capacity} because {ev.Registrations.Count} students are already registered.");

            ev.Title = dto.Title.Trim();
            ev.Description = dto.Description?.Trim() ?? string.Empty;
            ev.Venue = dto.Venue.Trim();
            ev.EventDate = dto.EventDate;
            ev.Capacity = dto.Capacity;
            ev.Category = dto.Category?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();

            return MapToDto(ev);
        }

        public async Task DeleteAsync(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);

            if (ev == null)
                throw new NotFoundException($"Event with id {eventId} was not found.");

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<EventResponseDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new BadRequestException("Search query cannot be empty.");

            var term = query.Trim().ToLower();

            var events = await _context.Events
                .Include(e => e.Registrations)
                .Include(e => e.Feedbacks)
                .Where(e => e.Title.ToLower().Contains(term) || e.Venue.ToLower().Contains(term))
                .OrderBy(e => e.EventDate)
                .ToListAsync();

            return events.Select(MapToDto);
        }

        public async Task<IEnumerable<EventResponseDto>> FilterAsync(string? sort, string? venue)
        {
            var query = _context.Events
                .Include(e => e.Registrations)
                .Include(e => e.Feedbacks)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(venue))
            {
                var venueTerm = venue.Trim().ToLower();
                query = query.Where(e => e.Venue.ToLower().Contains(venueTerm));
            }

            query = sort?.Trim().ToLower() switch
            {
                "venue" => query.OrderBy(e => e.Venue),
                "date" => query.OrderBy(e => e.EventDate),
                _ => query.OrderBy(e => e.EventDate) // default sort
            };

            var events = await query.ToListAsync();

            return events.Select(MapToDto);
        }

        private static EventResponseDto MapToDto(Event ev)
        {
            var registeredCount = ev.Registrations?.Count ?? 0;
            var feedbacks = ev.Feedbacks ?? new List<Feedback>();

            return new EventResponseDto
            {
                EventId = ev.EventId,
                Title = ev.Title,
                Description = ev.Description,
                Venue = ev.Venue,
                EventDate = ev.EventDate,
                Capacity = ev.Capacity,
                Category = ev.Category,
                RegisteredCount = registeredCount,
                AvailableSeats = Math.Max(ev.Capacity - registeredCount, 0),
                AverageRating = feedbacks.Any() ? Math.Round(feedbacks.Average(f => f.Rating), 2) : 0,
                CreatedAt = ev.CreatedAt
            };
        }

        // UI helper methods
        public async Task<List<Event>> GetAllEventsAsync()
        {
            return await _context.Events.OrderBy(e => e.EventDate).ToListAsync();
        }

        public async Task<Event?> GetEventByIdAsync(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task CreateEventAsync(CreateEventDto dto)
        {
            if (dto.EventDate <= DateTime.Now)
                throw new BadRequestException("EventDate must be a future date when creating a new event.");

            var ev = new Event
            {
                Title = dto.Title.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                Venue = dto.Venue.Trim(),
                EventDate = dto.EventDate,
                Capacity = dto.Capacity,
                Category = dto.Category?.Trim() ?? string.Empty
            };

            _context.Events.Add(ev);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateEventAsync(int id, UpdateEventDto dto)
        {
            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (ev == null)
                throw new NotFoundException($"Event with id {id} was not found.");

            if (dto.Capacity < ev.Registrations.Count)
                throw new BadRequestException(
                    $"Capacity cannot be set to {dto.Capacity} because {ev.Registrations.Count} students are already registered.");

            ev.Title = dto.Title.Trim();
            ev.Description = dto.Description?.Trim() ?? string.Empty;
            ev.Venue = dto.Venue.Trim();
            ev.EventDate = dto.EventDate;
            ev.Capacity = dto.Capacity;
            ev.Category = dto.Category?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteEventAsync(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null)
                throw new NotFoundException($"Event with id {id} was not found.");

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
        }
    }
}
