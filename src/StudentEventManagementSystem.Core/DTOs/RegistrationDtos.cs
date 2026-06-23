using System.ComponentModel.DataAnnotations;

namespace StudentEventManagementSystem.Core.DTOs
{
    /// <summary>
    /// Payload used to register a student for an event. POST /api/registrations
    /// </summary>
    public class CreateRegistrationDto
    {
        [Required(ErrorMessage = "StudentId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "StudentId must be a valid positive id.")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "EventId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "EventId must be a valid positive id.")]
        public int EventId { get; set; }
    }

    public class RegistrationResponseDto
    {
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
    }
}
