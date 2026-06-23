using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.Entities;
using StudentEventManagementSystem.Core.DTOs;

namespace StudentEventManagementSystem.API.Pages.Registrations
{
    public class IndexModel : PageModel
    {
        private readonly IRegistrationService _registrationService;
        private readonly IStudentService _studentService;
        private readonly IEventService _eventService;

        public IndexModel(IRegistrationService registrationService, IStudentService studentService, IEventService eventService)
        {
            _registrationService = registrationService;
            _studentService = studentService;
            _eventService = eventService;
        }

        public List<Registration> Registrations { get; set; } = new();
        public List<Student> Students { get; set; } = new();
        public List<Event> Events { get; set; } = new();

        [BindProperty]
        public CreateRegistrationDto NewRegistration { get; set; } = new();

        public async Task OnGetAsync()
        {
            Registrations = await _registrationService.GetAllRegistrationsAsync();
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

            await _registrationService.RegisterForEventAsync(NewRegistration);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _registrationService.DeleteRegistrationAsync(id);
            return RedirectToPage();
        }
    }
}
