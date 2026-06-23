using System.ComponentModel.DataAnnotations;

namespace StudentEventManagementSystem.Core.DTOs
{
    /// <summary>
    /// Shape of an Event returned to API clients.
    /// </summary>
    public class EventResponseDto
    {
        public int EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public int Capacity { get; set; }
        public string Category { get; set; } = string.Empty;
        public int RegisteredCount { get; set; }
        public int AvailableSeats { get; set; }
        public double AverageRating { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Payload used to create a new event. POST /api/events
    /// </summary>
    public class CreateEventDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Venue is required.")]
        [StringLength(150, ErrorMessage = "Venue cannot exceed 150 characters.")]
        public string Venue { get; set; } = string.Empty;

        [Required(ErrorMessage = "EventDate is required.")]
        public DateTime EventDate { get; set; }

        [Range(1, 100000, ErrorMessage = "Capacity must be at least 1.")]
        public int Capacity { get; set; } = 50;

        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
        public string Category { get; set; } = string.Empty;
    }

    /// <summary>
    /// Payload used to update an existing event. PUT /api/events/{id}
    /// </summary>
    public class UpdateEventDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Venue is required.")]
        [StringLength(150, ErrorMessage = "Venue cannot exceed 150 characters.")]
        public string Venue { get; set; } = string.Empty;

        [Required(ErrorMessage = "EventDate is required.")]
        public DateTime EventDate { get; set; }

        [Range(1, 100000, ErrorMessage = "Capacity must be at least 1.")]
        public int Capacity { get; set; }

        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters.")]
        public string Category { get; set; } = string.Empty;
    }
}
