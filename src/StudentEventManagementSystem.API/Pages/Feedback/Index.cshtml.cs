using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.DTOs;
using FeedbackEntity = StudentEventManagementSystem.Core.Entities.Feedback;

namespace StudentEventManagementSystem.API.Pages.Feedback
{
    public class IndexModel : PageModel
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IStudentService _studentService;
        private readonly IEventService _eventService;

        public IndexModel(IFeedbackService feedbackService, IStudentService studentService, IEventService eventService)
        {
            _feedbackService = feedbackService;
            _studentService = studentService;
            _eventService = eventService;
        }

        public List<FeedbackEntity> Feedbacks { get; set; } = new();
        public List<Student> Students { get; set; } = new();
        public List<Event> Events { get; set; } = new();

        [BindProperty]
        public CreateFeedbackDto NewFeedback { get; set; } = new();

        public async Task OnGetAsync()
        {
            Feedbacks = await _feedbackService.GetAllFeedbackAsync();
            Students = await _studentService.GetAllStudentsAsync();
            Events = await _eventService.GetAllEventsAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            await _feedbackService.SubmitFeedbackAsync(NewFeedback);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _feedbackService.DeleteFeedbackAsync(id);
            return RedirectToPage();
        }
    }
}
