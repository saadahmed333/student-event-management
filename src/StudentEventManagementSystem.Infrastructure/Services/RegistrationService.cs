using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.Exceptions;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Infrastructure.Data;

namespace StudentEventManagementSystem.Infrastructure.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _context;

        public RegistrationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RegistrationResponseDto> RegisterAsync(CreateRegistrationDto dto)
        {
            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null)
                throw new NotFoundException($"Student with id {dto.StudentId} was not found.");

            var ev = await _context.Events
                .Include(e => e.Registrations)
                .FirstOrDefaultAsync(e => e.EventId == dto.EventId);

            if (ev == null)
                throw new NotFoundException($"Event with id {dto.EventId} was not found.");

            if (ev.EventDate <= DateTime.UtcNow)
                throw new BadRequestException("Cannot register for an event that has already taken place.");

            var alreadyRegistered = await _context.Registrations
                .AnyAsync(r => r.StudentId == dto.StudentId && r.EventId == dto.EventId);

            if (alreadyRegistered)
                throw new ConflictException("This student is already registered for this event.");

            if (ev.Registrations.Count >= ev.Capacity)
                throw new ConflictException("This event has reached its maximum capacity.");

            var registration = new Registration
            {
                StudentId = dto.StudentId,
                EventId = dto.EventId
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            return new RegistrationResponseDto
            {
                RegistrationId = registration.RegistrationId,
                StudentId = student.StudentId,
                StudentName = student.FullName,
                EventId = ev.EventId,
                EventTitle = ev.Title,
                RegisteredAt = registration.RegisteredAt
            };
        }

        public async Task<IEnumerable<RegistrationResponseDto>> GetByEventAsync(int eventId)
        {
            var eventExists = await _context.Events.AnyAsync(e => e.EventId == eventId);
            if (!eventExists)
                throw new NotFoundException($"Event with id {eventId} was not found.");

            var registrations = await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Event)
                .Where(r => r.EventId == eventId)
                .OrderBy(r => r.RegisteredAt)
                .ToListAsync();

            return registrations.Select(MapToDto);
        }

        public async Task<IEnumerable<RegistrationResponseDto>> GetByStudentAsync(int studentId)
        {
            var studentExists = await _context.Students.AnyAsync(s => s.StudentId == studentId);
            if (!studentExists)
                throw new NotFoundException($"Student with id {studentId} was not found.");

            var registrations = await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Event)
                .Where(r => r.StudentId == studentId)
                .OrderBy(r => r.RegisteredAt)
                .ToListAsync();

            return registrations.Select(MapToDto);
        }

        private static RegistrationResponseDto MapToDto(Registration r) => new RegistrationResponseDto
        {
            RegistrationId = r.RegistrationId,
            StudentId = r.StudentId,
            StudentName = r.Student.FullName,
            EventId = r.EventId,
            EventTitle = r.Event.Title,
            RegisteredAt = r.RegisteredAt
        };

        // UI helper methods
        public async Task<List<Registration>> GetAllRegistrationsAsync()
        {
            return await _context.Registrations
                .Include(r => r.Student)
                .Include(r => r.Event)
                .OrderBy(r => r.RegisteredAt)
                .ToListAsync();
        }

        public async Task RegisterForEventAsync(CreateRegistrationDto dto)
        {
            await RegisterAsync(dto);
        }

        public async Task DeleteRegistrationAsync(int id)
        {
            var registration = await _context.Registrations.FindAsync(id);
            if (registration == null)
                throw new NotFoundException($"Registration with id {id} was not found.");

            _context.Registrations.Remove(registration);
            await _context.SaveChangesAsync();
        }
    }
}
