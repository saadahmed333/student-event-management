using Microsoft.AspNetCore.Mvc;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Interfaces;

namespace StudentEventManagementSystem.API.Controllers
{
    /// <summary>
    /// Manages student events: listing, creation, updates, deletion, search and filtering.
    /// </summary>
    [ApiController]
    [Route("api/events")]
    [Produces("application/json")]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;

        public EventsController(IEventService eventService)
        {
            _eventService = eventService;
        }

        /// <summary>
        /// GET /api/events - Lists all upcoming events (supports optional pagination).
        /// </summary>
        /// <param name="pageNumber">1-based page number (default 1).</param>
        /// <param name="pageSize">Number of items per page (default 10, max 200).</param>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<EventResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<EventResponseDto>>> GetUpcomingEvents(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _eventService.GetUpcomingEventsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        /// <summary>
        /// GET /api/events/{id} - Retrieves a single event by id.
        /// </summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventResponseDto>> GetById(int id)
        {
            var result = await _eventService.GetByIdAsync(id);
            return Ok(result);
        }

        /// <summary>
        /// GET /api/events/search?query=xyz - Searches events by name (Title) or venue.
        /// </summary>
        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<EventResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<EventResponseDto>>> Search([FromQuery] string query)
        {
            var results = await _eventService.SearchAsync(query);
            return Ok(results);
        }

        /// <summary>
        /// GET /api/events/filter?sort=date&amp;venue=Auditorium - Filters/sorts events
        /// by date or venue, optionally narrowed down to a specific venue.
        /// </summary>
        [HttpGet("filter")]
        [ProducesResponseType(typeof(IEnumerable<EventResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<EventResponseDto>>> Filter(
            [FromQuery] string? sort,
            [FromQuery] string? venue)
        {
            var results = await _eventService.FilterAsync(sort, venue);
            return Ok(results);
        }

        /// <summary>
        /// POST /api/events - Creates a new event.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<EventResponseDto>> Create([FromBody] CreateEventDto dto)
        {
            var created = await _eventService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.EventId }, created);
        }

        /// <summary>
        /// PUT /api/events/{id} - Updates an existing event.
        /// </summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(EventResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<EventResponseDto>> Update(int id, [FromBody] UpdateEventDto dto)
        {
            var updated = await _eventService.UpdateAsync(id, dto);
            return Ok(updated);
        }

        /// <summary>
        /// DELETE /api/events/{id} - Deletes an event.
        /// </summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            await _eventService.DeleteAsync(id);
            return NoContent();
        }
    }
}
