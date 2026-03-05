namespace MvcRoutingDynamicInteraction_net10.Models
{
    public interface IProjectRepository
    {
        IEnumerable<Project> GetAll(string? query = null);
        Project? Get(int id);
        Project Add(Project project);
        bool Update(int id, Project project);
        bool Delete(int id);
    }
}
