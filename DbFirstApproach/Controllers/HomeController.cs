using DbFirstApproach.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DbFirstApproach.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SchoolMSContext context;

        public HomeController(ILogger<HomeController> logger, SchoolMSContext context)
        {
            _logger = logger;
            this.context = context;
        }

        public async Task <IActionResult> Index()
        {
            var student = await context.Students.ToListAsync();
            return View(student);
        }

        public IActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public async Task <IActionResult> AddStudent(Student std)
        {
            if (ModelState.IsValid)
            {
               await context.Students.AddAsync(std);
                await context.SaveChangesAsync();
                TempData["insert_success"] = "Student Inserted Successfully"; 
                return RedirectToAction("Index");
            }
            return View(std);
        }
        [HttpGet]

        public async Task <IActionResult> EditStudent (int? id)
        {
            if(id == null || context.Students == null)
            {
                return NotFound();
            }
            var student = await context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]

        public async Task <IActionResult> EditStudent(int? id, Student std)
        {
            if (id != std.StdId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                context.Students.Update(std);
                await context.SaveChangesAsync();
                TempData["update_success"] = "Student Updated Successfully";
                return RedirectToAction("Index");
            }
            return View(std);
        }
        [HttpGet]

        public async Task<IActionResult> DeleteStudent(int? id)
        {
            if (id == null || context.Students == null)
            {
                return NotFound();
            }
            var student = await context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }

        [HttpPost]

        public async Task<IActionResult> DeleteStudentConfirmed(int? id)
        {
            if (id == null || context.Students == null)
            {
                return NotFound();
            }
            var std = await context.Students.FindAsync(id);
            if (std != null)
            {
                context.Students.Remove(std);
                await context.SaveChangesAsync();
                TempData["delete_success"] = "Student deleted Successfully";
                return RedirectToAction("Index");
            }
            return View(std);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}