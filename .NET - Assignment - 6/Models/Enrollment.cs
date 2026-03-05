
namespace StudentCourseApp_MVC_net10.Models
{
    public class Enrollment
    {
        public Guid StudentId { get; set; }
        public Student? Student { get; set; }
        public Guid CourseId { get; set; }
        public Course? Course { get; set; }
        public string? Grade { get; set; }
    }
}
