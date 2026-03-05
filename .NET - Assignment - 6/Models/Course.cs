
using System.ComponentModel.DataAnnotations;

namespace StudentCourseApp_MVC_net10.Models
{
    public class Course
    {
        public Guid Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
