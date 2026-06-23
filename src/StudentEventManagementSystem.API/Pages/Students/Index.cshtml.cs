using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentEventManagementSystem.Core.Interfaces;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.API.Pages.Students
{
    public class IndexModel : PageModel
    {
        private readonly IStudentService _studentService;

        public IndexModel(IStudentService studentService)
        {
            _studentService = studentService;
        }

        public List<Student> Students { get; set; } = new();

        public async Task OnGetAsync()
        {
            Students = await _studentService.GetAllStudentsAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return RedirectToPage();
        }
    }
}
