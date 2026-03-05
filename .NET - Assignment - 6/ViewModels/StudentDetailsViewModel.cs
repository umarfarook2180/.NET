
using StudentCourseApp_MVC_net10.Models;

namespace StudentCourseApp_MVC_net10.ViewModels
{
    public class StudentDetailsViewModel
    {
        public Student Student { get; set; } = new();
        public List<Course> Courses { get; set; } = new();
    }
}
