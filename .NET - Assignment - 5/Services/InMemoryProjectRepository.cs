
using ProjectTracker.Models;
using System.Collections.Concurrent;

namespace ProjectTracker.Services
{
    public class InMemoryProjectRepository : IProjectRepository
    {
        private readonly ConcurrentDictionary<int, Project> _store = new();
        private int _nextId = 1;

        public InMemoryProjectRepository()
        {
            // Seed with a couple of projects
            Add(new Project { Name = "Website Redesign", Description = "Revamp UI/UX and improve performance.", StartDate = DateTime.Today.AddDays(-30) });
            Add(new Project { Name = "Mobile App", Description = "New cross-platform mobile app.", StartDate = DateTime.Today.AddDays(-10) });
        }

        public IEnumerable<Project> GetAll() => _store.Values.OrderBy(p => p.Id);

        public Project? GetById(int id)
        {
            _store.TryGetValue(id, out var project);
            return project;
        }

        public void Add(Project project)
        {
            var id = Interlocked.Increment(ref _nextId);
            project.Id = id;
            _store[id] = project;
        }
    }
}
