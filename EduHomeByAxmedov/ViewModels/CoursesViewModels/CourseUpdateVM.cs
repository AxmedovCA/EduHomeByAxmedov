using System.ComponentModel.DataAnnotations;

namespace EduHomeByAxmedov.ViewModels.CoursesViewModels
{
	public class CourseUpdateVM
	{
		public int Id { get; set; }
		[Required]
		public string Title { get; set; }
		[Required]
		public string Description { get; set; }
		[Required]
		public double Price { get; set; }
		public List<IFormFile> Images { get; set; } = new();
		public List<string> ImageUrls { get; set; } = new();
	}
}
