using Microsoft.AspNetCore.Mvc;

namespace EduHomeByAxmedov.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
