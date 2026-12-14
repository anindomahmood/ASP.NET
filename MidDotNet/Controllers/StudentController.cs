using Microsoft.AspNetCore.Mvc;
using MidDotNet.Models;

namespace MidDotNet.Controllers
{
    public class StudentController : Controller
    {
       
        private static List<Student> students = new List<Student>();

        public IActionResult Index()
        {
            return View(students);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            students.Add(student);
            TempData["msg"] = "Student added successfully!";
            return RedirectToAction("Index");
        }
    }   

    
}