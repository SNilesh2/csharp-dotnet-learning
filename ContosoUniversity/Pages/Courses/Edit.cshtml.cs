using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;
using ContosoUniversity.Data;

namespace ContosoUniversity.Pages.Courses;

public class EditModel : DepartmentNamePageModel
{
    private readonly SchoolContext _context;

    public EditModel(SchoolContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Course Course { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var course = await _context.Courses
            .Include(c => c.Department)
            .FirstOrDefaultAsync(m => m.CourseID == id);

        if (course is null)
        {
            return NotFound();
        }
        Course = course;

        PopulateDepartmentsDropDownList(_context,Course.DepartmentID);
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var courseToUpdate = await _context.Courses.FindAsync(id);

        if (courseToUpdate == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync<Course>(
             courseToUpdate,
             "course",   // Prefix for form value.
               c => c.Credits, c => c.DepartmentID, c => c.Title))
        {
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        // Repopulate departments dropdown. courseToUpdate.DepartmentID determines the selected item.
        PopulateDepartmentsDropDownList(_context, courseToUpdate.DepartmentID);
        return Page();
    }

}
