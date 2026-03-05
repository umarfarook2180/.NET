using Microsoft.AspNetCore.Mvc;
using MvcRoutingDynamicInteraction_net10.Models;

namespace MvcRoutingDynamicInteraction_net10.Controllers
{
    [Route("projects")]
    public class ProjectsController : Controller
    {
        private readonly IProjectRepository _repo;
        public ProjectsController(IProjectRepository repo) => _repo = repo;

        // GET /projects or /projects?q=
        [HttpGet("")]
        public IActionResult Index([FromQuery] string? q)
        {
            ViewData["Query"] = q;
            var items = _repo.GetAll(q);
            return View(items);
        }

        // GET /projects/details/5
        [HttpGet("details/{id:int}")]
        public IActionResult Details(int id)
        {
            var item = _repo.Get(id);
            if (item is null) return NotFound();
            return View(item);
        }

        // GET /projects/add
        [HttpGet("add")]
        public IActionResult Create()
        {
            return View(new Project { StartDate = DateTime.Today, Status = "Planned" });
        }

        // POST /projects/add
        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Project model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var added = _repo.Add(model);
            TempData["Toast"] = $"Project '{added.Title}' created successfully!";
            return RedirectToAction(nameof(Details), new { id = added.Id });
        }

        // GET /projects/edit/5
        [HttpGet("edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            var item = _repo.Get(id);
            if (item is null) return NotFound();
            return View(item);
        }

        // POST /projects/edit/5
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Project model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!_repo.Update(id, model))
                return NotFound();

            TempData["Toast"] = $"Project '{model.Title}' updated.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST /projects/delete/5
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!_repo.Delete(id)) return NotFound();
            TempData["Toast"] = "Project deleted.";
            return RedirectToAction(nameof(Index));
        }
    }
}
