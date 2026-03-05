using System.Collections.Concurrent;

namespace MvcRoutingDynamicInteraction_net10.Models
{
    public class InMemoryProjectRepository : IProjectRepository
    {
        private static readonly ConcurrentDictionary<int, Project> _items = new();
        private static int _id = 0;

        static InMemoryProjectRepository()
        {
            var repo = new InMemoryProjectRepository();
            repo.Add(new Project
            {
                Title = "TechNova CMS",
                Description = "Internal knowledge portal content system",
                StartDate = DateTime.Today.AddDays(-20),
                Budget = 250000,
                Status = "In Progress"
            });
            repo.Add(new Project
            {
                Title = "Pulse Analytics",
                Description = "Customer engagement analytics",
                StartDate = DateTime.Today.AddDays(-45),
                Budget = 125000,
                Status = "On Hold"
            });
        }

        public Project Add(Project project)
        {
            int id = System.Threading.Interlocked.Increment(ref _id);
            project.Id = id;
            _items[id] = project;
            return project;
        }

        public bool Delete(int id) => _items.TryRemove(id, out _);

        public Project? Get(int id) => _items.TryGetValue(id, out var p) ? p : null;

        public IEnumerable<Project> GetAll(string? query = null)
        {
            var all = _items.Values.OrderByDescending(p => p.StartDate).ThenBy(p => p.Title);
            if (string.IsNullOrWhiteSpace(query)) return all;
            query = query.Trim().ToLowerInvariant();
            return all.Where(p => (p.Title?.ToLowerInvariant().Contains(query) ?? false)
                               || (p.Description?.ToLowerInvariant().Contains(query) ?? false)
                               || (p.Status?.ToLowerInvariant().Contains(query) ?? false));
        }

        public bool Update(int id, Project project)
        {
            if (!_items.ContainsKey(id)) return false;
            project.Id = id;
            _items[id] = project;
            return true;
        }
    }
}
