using System.ComponentModel.DataAnnotations;

namespace StudentEventManagementSystem.Core.DTOs
{
    /// <summary>
    /// Payload used to submit feedback for a completed event. POST /api/feedback
    /// </summary>
    public class CreateFeedbackDto
    {
        [Required(ErrorMessage = "StudentId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a valid positive id.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "EventId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "EventId must be a valid positive id.")]
        public int EventId { get; set; }

        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(2000, ErrorMessage = "Comment cannot exceed 2000 characters.")]
        public string Comment { get; set; } = string.Empty;
    }

    public class FeedbackResponseDto
    {
        public int FeedbackId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
