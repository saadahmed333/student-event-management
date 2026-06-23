using System.Collections.Generic;

namespace StudentEventManagementSystem.Core.Entities
{
    /// <summary>
    /// Represents a student event (seminar, workshop, fest, competition, etc.).
    /// </summary>
    public class Event
    {
        public int EventId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Venue { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        /// <summary>
        /// Maximum number of students that can register for this event.
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Optional category/tag for the event, e.g. "Technical", "Cultural", "Sports".
        /// </summary>
        public string Category { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties - many-to-many with Student through Registration
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
