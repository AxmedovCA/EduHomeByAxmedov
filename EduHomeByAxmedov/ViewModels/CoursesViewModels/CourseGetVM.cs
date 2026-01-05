namespace EduHomeByAxmedov.ViewModels.CoursesViewModels
{
	public class CourseGetVM
	{
		public int Id { get; set; }

		public string Title { get; set; }
		public string Description { get; set; }
		public double Price { get; set; }
		public List<string> ImageUrls { get; set; } = new();
	}
}
