using Microsoft.EntityFrameworkCore;
using ProjectTrackerPro.Data;
using ProjectTrackerPro.Models;

namespace ProjectTrackerPro.Services
{
    public class ProjectService : IProjectService
    {
        private readonly AppDbContext _context;

        public ProjectService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Project>> GetAllProjectsAsync()
        {
            return await _context.Projects
                .Include(p => p.AssignedTo)
                .Include(p => p.CreatedBy)
                .ToListAsync();
        }

        public async Task<List<Project>> GetProjectsForUserAsync(string userId)
        {
            return await _context.Projects
                .Where(p => p.AssignedToId == userId)
                .Include(p => p.AssignedTo)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            return await _context.Projects
                .Include(p => p.AssignedTo)
                .Include(p => p.CreatedBy)
                .FirstOrDefaultAsync(p => p.ProjectId == id);
        }

        public async Task CreateAsync(Project project)
        {
            _context.Projects.Add(project);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Project project)
        {
            _context.Projects.Update(project);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();
            }
        }
    }
}