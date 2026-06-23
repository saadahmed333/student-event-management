using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.DTOs;

namespace StudentEventManagementSystem.API.Pages.Students
{
    public class EditModel : PageModel
    {
        private readonly IStudentService _studentService;

        [BindProperty]
        public UpdateStudentDto Student { get; set; } = new();

        public EditModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            Student = new UpdateStudentDto
            {
                FullName = student.FullName,
                Email = student.Email,
                RollNumber = student.RollNumber,
                Department = student.Department
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            await _studentService.UpdateStudentAsync(id, Student);
            return RedirectToPage("Index");
        }
    }
}
