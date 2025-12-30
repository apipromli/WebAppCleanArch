using WebAppCleanArch.Domain.Entities;

namespace WebAppCleanArch.Web.ViewModels
{
    public class StudentCourseVM
    {
        public Student Student { get; set; } = new Student();

        // semua course untuk checkbox / dropdown
        public List<Course> AllCourses { get; set; } = new();

        // course yang dipilih
        public List<int> SelectedCourseIds { get; set; } = new();
    }
}
