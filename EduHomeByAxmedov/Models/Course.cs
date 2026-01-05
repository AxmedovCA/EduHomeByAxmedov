namespace EduHomeByAxmedov.Models
{
    public class Course
    {
        public int Id { get; set; }
      
        public string Title { get; set; }

        public string Description { get; set; }

        public double Price{ get; set; }

        public ICollection<CourseImage> CourseImages { get; set; } = new List<CourseImage>();
       public ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();
    }
}
