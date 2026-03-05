
using System.ComponentModel.DataAnnotations;

namespace StudentCourseApp_MVC_net10.Models
{
    public class Student
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Enrollment Date")]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow.Date;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
