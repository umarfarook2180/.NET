
using System.ComponentModel.DataAnnotations;
using StudentCourseApp_MVC_net10.Models;

namespace StudentCourseApp_MVC_net10.ViewModels
{
    public class StudentFormViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Enrollment Date")]
        [DataType(DataType.Date)]
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow.Date;

        public List<Course> AllCourses { get; set; } = new();
        public List<Guid> SelectedCourseIds { get; set; } = new();
    }
}
