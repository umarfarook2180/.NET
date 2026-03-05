using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Models;
using ProjectTracker.Services;

namespace ProjectTracker.Controllers
{
    public class ProjectsController : Controller
    {
        // Dependency on abstraction (interface), not concrete class
        private readonly IProjectService _projectService;

        // Constructor Injection
        public ProjectsController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        // GET: /Projects
        public IActionResult Index()
        {
            var projects = _projectService.GetAll();
            return View(projects);
        }

        // GET: /Projects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Projects/Create
        [HttpPost]
        public IActionResult Create(Project project)
        {
            if (ModelState.IsValid)
            {
                _projectService.Create(project);
                return RedirectToAction(nameof(Index));
            }

            return View(project);
        }

        // GET: /Projects/Delete/5
        public IActionResult Delete(int id)
        {
            _projectService.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}