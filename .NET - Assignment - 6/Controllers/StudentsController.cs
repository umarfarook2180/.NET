
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentCourseApp_MVC_net10.Data;
using StudentCourseApp_MVC_net10.Models;
using StudentCourseApp_MVC_net10.ViewModels;

namespace StudentCourseApp_MVC_net10.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _db;

        public StudentsController(AppDbContext db)
        {
            _db = db;
        }

        // GET: /Students
        public async Task<IActionResult> Index()
        {
            var students = await _db.Students.AsNoTracking().ToListAsync();
            return View(students);
        }

        // GET: /Students/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var student = await _db.Students
                .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            var vm = new StudentDetailsViewModel
            {
                Student = student,
                Courses = student.Enrollments.Select(e => e.Course!).ToList()
            };
            return View(vm);
        }

        // GET: /Students/Create
        public IActionResult Create()
        {
            var vm = new StudentFormViewModel
            {
                AllCourses = _db.Courses.AsNoTracking().OrderBy(c => c.Title).ToList()
            };
            return View(vm);
        }

        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AllCourses = _db.Courses.AsNoTracking().OrderBy(c => c.Title).ToList();
                return View(vm);
            }

            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = vm.Name,
                Email = vm.Email,
                EnrollmentDate = vm.EnrollmentDate
            };

            foreach (var courseId in vm.SelectedCourseIds.Distinct())
            {
                _db.Enrollments.Add(new Enrollment { Student = student, CourseId = courseId });
            }

            _db.Students.Add(student);
            await _db.SaveChangesAsync();
            TempData["Status"] = "Student created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            var student = await _db.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            var vm = new StudentFormViewModel
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                EnrollmentDate = student.EnrollmentDate,
                AllCourses = await _db.Courses.AsNoTracking().OrderBy(c => c.Title).ToListAsync(),
                SelectedCourseIds = student.Enrollments.Select(e => e.CourseId).ToList()
            };
            return View(vm);
        }

        // POST: /Students/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, StudentFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                vm.AllCourses = await _db.Courses.AsNoTracking().OrderBy(c => c.Title).ToListAsync();
                return View(vm);
            }

            var student = await _db.Students
                .Include(s => s.Enrollments)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            student.Name = vm.Name;
            student.Email = vm.Email;
            student.EnrollmentDate = vm.EnrollmentDate;

            // Update enrollments
            var selected = vm.SelectedCourseIds.Distinct().ToHashSet();
            var existing = student.Enrollments.Select(e => e.CourseId).ToHashSet();

            // Remove
            var toRemove = student.Enrollments.Where(e => !selected.Contains(e.CourseId)).ToList();
            _db.Enrollments.RemoveRange(toRemove);

            // Add new
            var toAdd = selected.Except(existing);
            foreach (var cid in toAdd)
            {
                _db.Enrollments.Add(new Enrollment { StudentId = student.Id, CourseId = cid });
            }

            await _db.SaveChangesAsync();
            TempData["Status"] = "Student updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Students/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            var student = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // POST: /Students/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var student = await _db.Students.Include(s => s.Enrollments).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null)
            {
                TempData["Status"] = "Student not found.";
                return RedirectToAction(nameof(Index));
            }

            _db.Enrollments.RemoveRange(student.Enrollments);
            _db.Students.Remove(student);
            await _db.SaveChangesAsync();
            TempData["Status"] = "Student deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
