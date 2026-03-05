
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Models;
using ProjectTracker.Services;

namespace ProjectTracker.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly IProjectRepository _repo;

        public ProjectsController(IProjectRepository repo)
        {
            _repo = repo;
        }

        // GET: /Projects
        public IActionResult Index()
        {
            var projects = _repo.GetAll();
            return View(projects);
        }

        // GET: /Projects/Details/5
        public IActionResult Details(int id)
        {
            var project = _repo.GetById(id);
            if (project == null)
            {
                return NotFound();
            }
            return View(project);
        }

        // BONUS: Create new project (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Project { StartDate = DateTime.Today });
        }

        // BONUS: Create new project (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Project model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _repo.Add(model);
            return RedirectToAction(nameof(Index));
        }
    }
}
