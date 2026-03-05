using System.ComponentModel.DataAnnotations;

namespace MvcRoutingDynamicInteraction_net10.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Project Description")]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        [Required]
        public DateTime StartDate { get; set; } = DateTime.Today;

        [Range(0, 100000000, ErrorMessage = "Budget must be between 0 and 100,000,000")]
        [DataType(DataType.Currency)]
        public decimal Budget { get; set; }

        [Required]
        [Display(Name = "Status")]
        [RegularExpression("(Planned|In Progress|On Hold|Completed)", ErrorMessage = "Status must be one of: Planned, In Progress, On Hold, Completed")]
        public string Status { get; set; } = "Planned";
    }
}
