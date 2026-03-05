using System.ComponentModel.DataAnnotations;

namespace ProjectTrackerPro.Models
{
    public class ProjectTask
    {
        public int ProjectTaskId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;
    }
}