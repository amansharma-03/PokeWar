using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PracticeOfficeProject.Data;
using PracticeOfficeProject.Pages.Models;

namespace PracticeOfficeProject.Pages
{
    public class CreateEmployeeModel : PageModel
    {
        private readonly AppDbContext _context;

        public CreateEmployeeModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Employee Employee { get; set; }

        [TempData]
        public string Message { get; set; }

        public void OnGet() { }

        public IActionResult OnPost()
        {
            // Check if model binding/validation failed
            if (!ModelState.IsValid)
            {
                // Collect all validation errors for debugging
                var errors = string.Join("; ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));

                Message = $"Validation failed: {errors}";
                return Page();
            }

            try
            {
                // Make sure Employee object is not null
                if (Employee == null)
                {
                    Message = "Employee data is missing!";
                    return Page();
                }

                // Add and save
                _context.Employees.Add(Employee);
                _context.SaveChanges();

                Message = $"Employee {Employee.Name} added successfully!";

                // Clear the form
                ModelState.Clear();
                Employee = new Employee();

                return Page();
            }
            catch (Exception ex)
            {
                // Catch any database or other exceptions
                Message = $"Error saving employee: {ex.Message}";
                return Page();
            }
        }

    }
}
