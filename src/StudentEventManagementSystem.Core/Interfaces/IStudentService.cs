using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Core.Interfaces
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponseDto>> GetAllAsync();

        Task<StudentResponseDto> GetByIdAsync(int studentId);

        Task<StudentResponseDto> CreateAsync(CreateStudentDto dto);

        // UI helper methods
        Task<List<Student>> GetAllStudentsAsync();
        Task<Student?> GetStudentByIdAsync(int id);
        Task CreateStudentAsync(CreateStudentDto dto);
        Task UpdateStudentAsync(int id, UpdateStudentDto dto);
        Task DeleteStudentAsync(int id);
    }
}
