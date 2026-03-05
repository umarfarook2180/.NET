using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectTrackerPro.Data;
using ProjectTrackerPro.Models;

namespace ProjectTrackerPro.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        private readonly AppDbContext _context;

        public TasksController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(int projectId, string title)
        {
            var task = new ProjectTask
            {
                ProjectId = projectId,
                Title = title
            };

            _context.ProjectTasks.Add(task);
            await _context.SaveChangesAsync();

            return RedirectToAction("Edit", "Projects", new { id = projectId });
        }
    }
}