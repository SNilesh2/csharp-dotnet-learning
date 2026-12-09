using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.Models.SchoolViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Pages.Courses;

public class IndexModel : PageModel
{
    private readonly SchoolContext _context;

    public IndexModel(SchoolContext context)
    {
        _context = context;
    }


    // USING EAGER LOADING (INCLUDE) 

    //public IList<Course> Courses { get; set; } = default!;

    //public async Task OnGetAsync()
    //{
    //    Courses = await _context.Courses
    //        .Include(c => c.Department)
    //        .AsNoTracking()
    //        .ToListAsync();
    //}


    //USING PROJECTION (SELECT)
    public IList<CourseViewModel> CourseVM { get; set; }

    public async Task OnGetAsync()
    {
        CourseVM = await _context.Courses
            .Select(p => new CourseViewModel
            {
                CourseID = p.CourseID,
                Title = p.Title,
                Credits = p.Credits,
                DepartmentName = p.Department.Name
            })
            .ToListAsync();
    }
}
