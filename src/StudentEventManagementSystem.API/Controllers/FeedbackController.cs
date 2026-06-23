using Microsoft.AspNetCore.Mvc;
using StudentEventManagementSystem.Core.DTOs;
using StudentEventManagementSystem.Core.Interfaces;

namespace StudentEventManagementSystem.API.Controllers
{
    /// <summary>
    /// Manages feedback (rating + comment) submitted by students for completed events.
    /// </summary>
    [ApiController]
    [Route("api/feedback")]
    [Produces("application/json")]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbackController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        /// <summary>
        /// POST /api/feedback - Submits feedback for an event.
        /// Only allowed once the event date has passed, and only for students
        /// who registered for that event. One feedback entry per student/event.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(FeedbackResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<FeedbackResponseDto>> Submit([FromBody] CreateFeedbackDto dto)
        {
            var feedback = await _feedbackService.SubmitAsync(dto);
            return CreatedAtAction(nameof(GetByEvent), new { eventId = feedback.EventId }, feedback);
        }

        /// <summary>
        /// GET /api/feedback/event/{eventId} - Lists all feedback submitted for an event.
        /// </summary>
        [HttpGet("event/{eventId:int}")]
        [ProducesResponseType(typeof(IEnumerable<FeedbackResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<FeedbackResponseDto>>> GetByEvent(int eventId)
        {
            var feedback = await _feedbackService.GetByEventAsync(eventId);
            return Ok(feedback);
        }
    }
}
