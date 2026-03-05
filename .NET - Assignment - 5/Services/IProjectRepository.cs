
using ProjectTracker.Models;
using System.Collections.Generic;

namespace ProjectTracker.Services
{
    public interface IProjectRepository
    {
        IEnumerable<Project> GetAll();
        Project? GetById(int id);
        void Add(Project project);
    }
}
