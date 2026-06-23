using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.DTOs;

namespace StudentEventManagementSystem.API.Pages.Events
{
    public class CreateModel : PageModel
    {
        private readonly IEventService _eventService;

        [BindProperty]
        public CreateEventDto Event { get; set; } = new();

        public CreateModel(IEventService eventService)
        {
            _eventService = eventService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _eventService.CreateEventAsync(Event);
            return RedirectToPage("Index");
        }
    }
}
