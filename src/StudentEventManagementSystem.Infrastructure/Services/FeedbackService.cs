using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.Exceptions;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Infrastructure.Data;

namespace StudentEventManagementSystem.Infrastructure.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly AppDbContext _context;

        public FeedbackService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<FeedbackResponseDto> SubmitAsync(CreateFeedbackDto dto)
        {
            var student = await _context.Students.FindAsync(dto.StudentId);
            if (student == null)
                throw new NotFoundException($"Student with id {dto.StudentId} was not found.");

            var ev = await _context.Events.FindAsync(dto.EventId);
            if (ev == null)
                throw new NotFoundException($"Event with id {dto.EventId} was not found.");

            // Business rule: feedback is only allowed once the event has actually taken place.
            if (ev.EventDate > DateTime.UtcNow)
                throw new BadRequestException("Feedback can only be submitted after the event has taken place.");

            // Business rule: only students who registered for the event may leave feedback.
            var wasRegistered = await _context.Registrations
                .AnyAsync(r => r.StudentId == dto.StudentId && r.EventId == dto.EventId);

            if (!wasRegistered)
                throw new BadRequestException("Only students who registered for this event can submit feedback.");

            var alreadySubmitted = await _context.Feedbacks
                .AnyAsync(f => f.StudentId == dto.StudentId && f.EventId == dto.EventId);

            if (alreadySubmitted)
                throw new ConflictException("Feedback has already been submitted by this student for this event.");

            var feedback = new Feedback
            {
                StudentId = dto.StudentId,
                EventId = dto.EventId,
                Rating = dto.Rating,
                Comment = dto.Comment?.Trim() ?? string.Empty
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return new FeedbackResponseDto
            {
                FeedbackId = feedback.FeedbackId,
                StudentId = student.StudentId,
                StudentName = student.FullName,
                EventId = ev.EventId,
                EventTitle = ev.Title,
                Rating = feedback.Rating,
                Comment = feedback.Comment,
                SubmittedAt = feedback.SubmittedAt
            };
        }

        public async Task<IEnumerable<FeedbackResponseDto>> GetByEventAsync(int eventId)
        {
            var eventExists = await _context.Events.AnyAsync(e => e.EventId == eventId);
            if (!eventExists)
                throw new NotFoundException($"Event with id {eventId} was not found.");

            var feedbacks = await _context.Feedbacks
                .Include(f => f.Student)
                .Include(f => f.Event)
                .Where(f => f.EventId == eventId)
                .OrderByDescending(f => f.SubmittedAt)
                .ToListAsync();

            return feedbacks.Select(f => new FeedbackResponseDto
            {
                FeedbackId = f.FeedbackId,
                StudentId = f.StudentId,
                StudentName = f.Student.FullName,
                EventId = f.EventId,
                EventTitle = f.Event.Title,
                Rating = f.Rating,
                Comment = f.Comment,
                SubmittedAt = f.SubmittedAt
            });
        }

        // UI helper methods
        public async Task<List<Feedback>> GetAllFeedbackAsync()
        {
            return await _context.Feedbacks
                .Include(f => f.Student)
                .Include(f => f.Event)
                .OrderByDescending(f => f.SubmittedAt)
                .ToListAsync();
        }

        public async Task SubmitFeedbackAsync(CreateFeedbackDto dto)
        {
            await SubmitAsync(dto);
        }

        public async Task DeleteFeedbackAsync(int id)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
                throw new NotFoundException($"Feedback with id {id} was not found.");

            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();
        }
    }
}
