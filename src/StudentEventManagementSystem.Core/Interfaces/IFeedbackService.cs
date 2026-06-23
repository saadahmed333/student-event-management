using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Core.Interfaces
{
    public interface IFeedbackService
    {
        /// <summary>
        /// Submits feedback for an event. Throws BadRequestException if the event
        /// has not yet taken place, and ConflictException if feedback was already submitted.
        /// </summary>
        Task<FeedbackResponseDto> SubmitAsync(CreateFeedbackDto dto);

        Task<IEnumerable<FeedbackResponseDto>> GetByEventAsync(int eventId);

        // UI helper methods
        Task<List<Feedback>> GetAllFeedbackAsync();
        Task SubmitFeedbackAsync(CreateFeedbackDto dto);
        Task DeleteFeedbackAsync(int id);
    }
}
