using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.DTOs;

namespace StudentEventManagementSystem.API.Pages.Events
{
    public class EditModel : PageModel
    {
        private readonly IEventService _eventService;

        [BindProperty]
        public UpdateEventDto Event { get; set; } = new();

        public EditModel(IEventService eventService)
        {
            _eventService = eventService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var eventItem = await _eventService.GetEventByIdAsync(id);
            if (eventItem == null)
            {
                return NotFound();
            }

            Event = new UpdateEventDto
            {
                Title = eventItem.Title,
                Description = eventItem.Description,
                Venue = eventItem.Venue,
                EventDate = eventItem.EventDate,
                Capacity = eventItem.Capacity,
                Category = eventItem.Category
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _eventService.UpdateEventAsync(id, Event);
            return RedirectToPage("Index");
        }
    }
}
