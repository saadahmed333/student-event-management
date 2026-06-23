using System.ComponentModel.DataAnnotations;

namespace StudentEventManagementSystem.Core.DTOs
{
    public class StudentResponseDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RollNumber { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Payload used to register a new student record. POST /api/students
    /// </summary>
    public class CreateStudentDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "FullName must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "RollNumber is required.")]
        [StringLength(50, ErrorMessage = "RollNumber cannot exceed 50 characters.")]
        public string RollNumber { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters.")]
        public string Department { get; set; } = string.Empty;
    }

    /// <summary>
    /// Payload used to update an existing student. PUT /api/students/{id}
    /// </summary>
    public class UpdateStudentDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "FullName must be between 2 and 150 characters.")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Email must be a valid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "RollNumber is required.")]
        [StringLength(50, ErrorMessage = "RollNumber cannot exceed 50 characters.")]
        public string RollNumber { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Department cannot exceed 100 characters.")]
        public string Department { get; set; } = string.Empty;
    }
}
