using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectTrackerPro.Models;

namespace ProjectTrackerPro.ViewModels
{
    public class ProjectFormViewModel
    {
        public Project Project { get; set; } = new Project();

        public List<SelectListItem> Users { get; set; } = new List<SelectListItem>();
    }
}