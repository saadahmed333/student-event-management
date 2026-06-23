using System.Collections.Generic;

namespace StudentEventManagementSystem.Core.Entities
{
    /// <summary>
    /// Represents a student who can register for events and submit feedback.
    /// </summary>
    public class Student
    {
        public int StudentId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// University / college roll number or registration number.
        /// </summary>
        public string RollNumber { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties - many-to-many with Event through Registration
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        public ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
    }
}
