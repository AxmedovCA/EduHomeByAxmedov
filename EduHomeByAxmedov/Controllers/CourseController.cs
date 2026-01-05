using Microsoft.AspNetCore.Mvc;

namespace EduHomeByAxmedov.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
