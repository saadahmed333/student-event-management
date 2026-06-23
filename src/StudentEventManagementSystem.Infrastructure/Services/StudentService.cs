using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.Exceptions;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Infrastructure.Data;

namespace StudentEventManagementSystem.Infrastructure.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;

        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllAsync()
        {
            var students = await _context.Students
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return students.Select(MapToDto);
        }

        public async Task<StudentResponseDto> GetByIdAsync(int studentId)
        {
            var student = await _context.Students.FindAsync(studentId);

            if (student == null)
                throw new NotFoundException($"Student with id {studentId} was not found.");

            return MapToDto(student);
        }

        public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            var rollNumber = dto.RollNumber.Trim();

            var duplicate = await _context.Students
                .AnyAsync(s => s.Email.ToLower() == email || s.RollNumber == rollNumber);

            if (duplicate)
                throw new ConflictException("A student with the same email or roll number already exists.");

            var student = new Student
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                RollNumber = rollNumber,
                Department = dto.Department?.Trim() ?? string.Empty
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return MapToDto(student);
        }

        private static StudentResponseDto MapToDto(Student s) => new StudentResponseDto
        {
            StudentId = s.StudentId,
            FullName = s.FullName,
            Email = s.Email,
            RollNumber = s.RollNumber,
            Department = s.Department,
            CreatedAt = s.CreatedAt
        };

        // UI helper methods
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.OrderBy(s => s.FullName).ToListAsync();
        }

        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task CreateStudentAsync(CreateStudentDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            var rollNumber = dto.RollNumber.Trim();

            var duplicate = await _context.Students
                .AnyAsync(s => s.Email.ToLower() == email || s.RollNumber == rollNumber);

            if (duplicate)
                throw new ConflictException("A student with the same email or roll number already exists.");

            var student = new Student
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email.Trim(),
                RollNumber = rollNumber,
                Department = dto.Department?.Trim() ?? string.Empty
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(int id, UpdateStudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                throw new NotFoundException($"Student with id {id} was not found.");

            student.FullName = dto.FullName.Trim();
            student.Email = dto.Email.Trim();
            student.RollNumber = dto.RollNumber.Trim();
            student.Department = dto.Department?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                throw new NotFoundException($"Student with id {id} was not found.");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }
    }
}
