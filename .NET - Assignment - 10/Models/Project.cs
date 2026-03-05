using System.ComponentModel.DataAnnotations;

namespace ProjectTrackerPro.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required]
        // public required string Title { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ProjectStatus Status { get; set; }

        public string? CreatedById { get; set; }
        public ApplicationUser? CreatedBy { get; set; }

        public string? AssignedToId { get; set; }
        public ApplicationUser? AssignedTo { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
    }
}