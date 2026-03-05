using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClosedXML.Excel;
using ProjectTrackerPro.Data;
using ProjectTrackerPro.Models;
using ProjectTrackerPro.Services;
using ProjectTrackerPro.ViewModels;

namespace ProjectTrackerPro.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<ProjectsController> _logger;
        private readonly AppDbContext _context;

        public ProjectsController(
            IProjectService projectService,
            UserManager<ApplicationUser> userManager,
            ILogger<ProjectsController> logger,
            AppDbContext context)
        {
            _projectService = projectService;
            _userManager = userManager;
            _logger = logger;
            _context = context;
        }

        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ExportExcel()
        {
            var projects = await _projectService.GetAllProjectsAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Projects");

            worksheet.Cell(1, 1).Value = "Title";
            worksheet.Cell(1, 2).Value = "Status";
            worksheet.Cell(1, 3).Value = "Assigned To";

            var row = 2;
            foreach (var p in projects)
            {
                worksheet.Cell(row, 1).Value = p.Title;
                worksheet.Cell(row, 2).Value = p.Status.ToString();
                worksheet.Cell(row, 3).Value = p.AssignedTo?.Email;
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Projects.xlsx");
        }

        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("Projects page accessed by {User}", User.Identity?.Name);

            var user = await _userManager.GetUserAsync(User);

            if (User.IsInRole(Roles.Admin) || User.IsInRole(Roles.Manager))
            {
                return View(await _projectService.GetAllProjectsAsync());
            }

            return View(await _projectService.GetProjectsForUserAsync(user!.Id));
        }

        [Authorize(Roles = "Admin,Manager")]
        public IActionResult Create()
        {
            var users = _userManager.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                })
                .ToList();

            return View(new ProjectFormViewModel
            {
                Users = users
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(ProjectFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Users = _userManager.Users
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id,
                        Text = u.Email
                    })
                    .ToList();

                return View(vm);
            }

            var currentUser = await _userManager.GetUserAsync(User);
            vm.Project.CreatedById = currentUser!.Id;

            await _projectService.CreateAsync(vm.Project);

            _context.AuditLogs.Add(new AuditLog
            {
                UserEmail = User.Identity?.Name ?? string.Empty,
                Action = "Created project: " + vm.Project.Title
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Project created successfully";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            var users = _userManager.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Id,
                    Text = u.Email
                })
                .ToList();

            return View(new ProjectFormViewModel
            {
                Project = project,
                Users = users
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Edit(ProjectFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Users = _userManager.Users
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id,
                        Text = u.Email
                    })
                    .ToList();

                return View(vm);
            }

            await _projectService.UpdateAsync(vm.Project);
            TempData["Success"] = "Project updated successfully";

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectService.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound();
            }

            return View(project);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _projectService.DeleteAsync(id);
            TempData["Success"] = "Project deleted successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
