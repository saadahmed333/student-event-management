namespace StudentEventManagementSystem.Core.Entities
{
    /// <summary>
    /// Feedback submitted by a student for an event they attended.
    /// Only allowed once the event date has passed.
    /// </summary>
    public class Feedback
    {
        public int FeedbackId { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        /// <summary>
        /// Rating from 1 (poor) to 5 (excellent).
        /// </summary>
        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
