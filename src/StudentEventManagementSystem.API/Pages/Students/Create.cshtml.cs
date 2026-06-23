using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.DTOs;

namespace StudentEventManagementSystem.API.Pages.Students
{
    public class CreateModel : PageModel
    {
        private readonly IStudentService _studentService;

        [BindProperty]
        public CreateStudentDto Student { get; set; } = new();

        public CreateModel(IStudentService studentService)
        {
            _studentService = studentService;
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

            await _studentService.CreateStudentAsync(Student);
            return RedirectToPage("Index");
        }
    }
}
