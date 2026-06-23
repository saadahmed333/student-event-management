using Microsoft.AspNetCore.Mvc;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Interfaces;

namespace StudentEventManagementSystem.API.Controllers
{
    /// <summary>
    /// Manages student registrations for events (the many-to-many
    /// Student &lt;-&gt; Event relationship).
    /// </summary>
    [ApiController]
    [Route("api/registrations")]
    [Produces("application/json")]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;

        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }

        /// <summary>
        /// POST /api/registrations - Registers a student for an event.
        /// Returns 409 Conflict if the student is already registered or the event is full.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(RegistrationResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<RegistrationResponseDto>> Register([FromBody] CreateRegistrationDto dto)
        {
            var registration = await _registrationService.RegisterAsync(dto);
            return CreatedAtAction(nameof(GetByEvent), new { eventId = registration.EventId }, registration);
        }

        /// <summary>
        /// GET /api/registrations/event/{eventId} - Lists all registrations for an event.
        /// </summary>
        [HttpGet("event/{eventId:int}")]
        [ProducesResponseType(typeof(IEnumerable<RegistrationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<RegistrationResponseDto>>> GetByEvent(int eventId)
        {
            var registrations = await _registrationService.GetByEventAsync(eventId);
            return Ok(registrations);
        }

        /// <summary>
        /// GET /api/registrations/student/{studentId} - Lists all events a student has registered for.
        /// </summary>
        [HttpGet("student/{studentId:int}")]
        [ProducesResponseType(typeof(IEnumerable<RegistrationResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<RegistrationResponseDto>>> GetByStudent(int studentId)
        {
            var registrations = await _registrationService.GetByStudentAsync(studentId);
            return Ok(registrations);
        }
    }
}
