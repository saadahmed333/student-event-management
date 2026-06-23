using Microsoft.AspNetCore.Mvc;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Interfaces;

namespace StudentEventManagementSystem.API.Controllers
{
    /// <summary>
    /// Manages student records. Students must exist before they can register
    /// for events or submit feedback.
    /// </summary>
    [ApiController]
    [Route("api/students")]
    [Produces("application/json")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>
        /// GET /api/students - Lists all students.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<StudentResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
        {
            var students = await _studentService.GetAllAsync();
            return Ok(students);
        }

        /// <summary>
        /// GET /api/students/{id} - Retrieves a single student by id.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        {
            var student = await _studentService.GetByIdAsync(id);
            return Ok(student);
        }

        /// <summary>
        /// POST /api/students - Creates a new student record.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<StudentResponseDto>> Create([FromBody] CreateStudentDto dto)
        {
            var created = await _studentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.StudentId }, created);
        }
    }
}
