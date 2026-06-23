namespace StudentEventManagementSystem.Core.Entities
{
    /// <summary>
    /// Join entity that models the many-to-many relationship between
    /// Student and Event, representing a student's registration for an event.
    /// </summary>
    public class Registration
    {
        public int RegistrationId { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}
