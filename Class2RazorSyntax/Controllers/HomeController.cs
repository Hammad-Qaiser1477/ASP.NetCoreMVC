using Class2RazorSyntax.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class2RazorSyntax.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Datashare()
        {
            //------------ViewData
            ViewData["name"] = "Hammad Qaiser";
            //------------ViewBag
            ViewBag.designation = "Student";
            //------------TempData
            TempData["cnic"] = true;

            //------array
            string[] emp = { "Sara", "Ali", "Ahmad", "Khan" };
            ViewBag.data = emp;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}