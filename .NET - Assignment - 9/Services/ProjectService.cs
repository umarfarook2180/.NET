using Microsoft.Extensions.Logging;
using ProjectTracker.Data;
using ProjectTracker.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProjectTracker.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(
            AppDbContext context,
            ILogger<ProjectService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Project> GetAll()
        {
            return _context.Projects.ToList();
        }

        public Project? GetById(int id)
        {
            return _context.Projects.Find(id);
        }

        public void Create(Project project)
        {
            _context.Projects.Add(project);
            _context.SaveChanges();

            _logger.LogInformation(
                "Created project: {Title}",
                project.Title
            );
        }

        public void Delete(int id)
        {
            var project = _context.Projects.Find(id);

            if (project != null)
            {
                _context.Projects.Remove(project);
                _context.SaveChanges();
                

                _logger.LogInformation(
                    "Deleted project: {Title}",
                    project.Title
                );
            }
        }
    }
}