using System.ComponentModel.DataAnnotations;

namespace EduHomeByAxmedov.ViewModels.CoursesViewModels
{
    public class CourseCreateVM
    {
		[Required]
		public string Title { get; set; }
		[Required]
		public string Description { get; set; }
		[Required]
		public double Price { get; set; }
		public List<IFormFile> Images { get; set; } = new();
	}
}
