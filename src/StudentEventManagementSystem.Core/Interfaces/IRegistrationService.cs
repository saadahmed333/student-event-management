using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Core.Interfaces
{
    public interface IRegistrationService
    {
        /// <summary>
        /// Registers a student for an event. Throws ConflictException if the student
        /// is already registered, or if the event has reached capacity.
        /// </summary>
        Task<RegistrationResponseDto> RegisterAsync(CreateRegistrationDto dto);

        Task<IEnumerable<RegistrationResponseDto>> GetByEventAsync(int eventId);

        Task<IEnumerable<RegistrationResponseDto>> GetByStudentAsync(int studentId);

        // UI helper methods
        Task<List<Registration>> GetAllRegistrationsAsync();
        Task RegisterForEventAsync(CreateRegistrationDto dto);
        Task DeleteRegistrationAsync(int id);
    }
}
