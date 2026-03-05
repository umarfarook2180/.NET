
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourseApp_MVC_net10.Data;

namespace StudentCourseApp_MVC_net10.Controllers
{
    public class CoursesController : Controller
    {
        private readonly AppDbContext _db;
        public CoursesController(AppDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var courses = await _db.Courses.AsNoTracking().OrderBy(c => c.Title).ToListAsync();
            return View(courses);
        }
    }
}
