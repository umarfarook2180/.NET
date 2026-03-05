using ProjectTracker.Models;
using System.Collections.Generic;

namespace ProjectTracker.Services
{
    public interface IProjectService
    {
        IEnumerable<Project> GetAll();
        Project? GetById(int id);
        void Create(Project project);
        void Delete(int id);
    }
}