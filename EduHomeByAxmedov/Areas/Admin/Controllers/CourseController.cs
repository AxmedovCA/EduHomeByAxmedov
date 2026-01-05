using EduHomeByAxmedov.Context;
using EduHomeByAxmedov.Helpers;
using EduHomeByAxmedov.Models;
using EduHomeByAxmedov.ViewModels.CoursesViewModels;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduHomeByAxmedov.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CourseController(AppDbContext _context, IWebHostEnvironment _environment) : Controller
	{
		public IActionResult Index()
		{
            var vms = _context.Courses.Include(c => c.CourseImages).Select(c => new CourseGetVM
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            Price = c.Price,
            ImageUrls = c.CourseImages.Select(ci => ci.ImageUrl).ToList()
        }).ToList();

            return View(vms);
        }

        [HttpGet]
        public IActionResult Create()
        {
            SendItemsWithViewBag();
            return View();
        }

        [HttpPost]
        public IActionResult Create(CourseCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                SendItemsWithViewBag();
                return View(vm);
            }

            if (vm.Images == null || !vm.Images.Any())
            {
                ModelState.AddModelError("Images", "Yalniz sekil formatinda data daxil ede bilersiz");
                SendItemsWithViewBag();
                return View(vm);
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");
            Directory.CreateDirectory(folderPath);

            Course course = new Course
            {
                Title = vm.Title,
                Description = vm.Description,
                Price = vm.Price,
                CourseImages = new List<CourseImage>()
            };

            foreach (var image in vm.Images)
            {
                if (!image.CheckType("image"))
                {
                    ModelState.AddModelError("Images", "Yalniz sekil formatinda data daxil ede bilersiz");
                    SendItemsWithViewBag();
                    return View(vm);
                }
                if (!image.CheckSize(2))
                {
                    ModelState.AddModelError("Images", "Max 2 mb sekil yukleye bilersiz");
                    SendItemsWithViewBag();
                    return View(vm);
                }

                string uniqueName = image.SaveFile(folderPath);

                course.CourseImages.Add(new CourseImage
                {
                    ImageName = uniqueName,                     
                    ImageUrl = "/assets/img/course/" + uniqueName,
                    Course = course
                });
            }

            _context.Courses.Add(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var course = _context.Courses
                .Include(c => c.CourseImages)
                .FirstOrDefault(c => c.Id == id);

            if (course == null) return NotFound();

            CourseUpdateVM vm = new CourseUpdateVM
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Price = course.Price,
                ImageUrls = course.CourseImages.Select(ci => ci.ImageUrl).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Update(CourseUpdateVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var course = _context.Courses
                .Include(c => c.CourseImages)
                .FirstOrDefault(c => c.Id == vm.Id);

            if (course == null) return NotFound();

            // Обновляем основные поля
            course.Title = vm.Title;
            course.Description = vm.Description;
            course.Price = vm.Price;

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");
            Directory.CreateDirectory(folderPath);

            if (vm.Images != null && vm.Images.Any())
            {
                foreach (var file in vm.Images)
                {
                    if (!file.CheckType("image") || !file.CheckSize(2))
                    {
                        ModelState.AddModelError("Images", "Incorrect type formate");
                        return View(vm);
                    }

                    string uniqueName = file.SaveFile(folderPath);

                    course.CourseImages.Add(new CourseImage
                    {
                        ImageName = uniqueName,                    
                        ImageUrl = "/assets/img/course/" + uniqueName, 
                        Course = course
                    });
                }
            }

            _context.Courses.Update(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    



        public IActionResult Delete(int id)
        {
            var course = _context.Courses.Include(c => c.CourseImages).FirstOrDefault(c => c.Id == id);
            if (course == null) return NotFound();

            string folderPath = Path.Combine(_environment.WebRootPath, "assets", "img", "course");
            foreach (var ci in course.CourseImages)
            {
                string path = Path.Combine(folderPath, ci.ImageUrl);
                if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        private void SendItemsWithViewBag()
        {
            var courses = _context.Courses.ToList();

            ViewBag.Categories = courses;

            
        }



    }
}
