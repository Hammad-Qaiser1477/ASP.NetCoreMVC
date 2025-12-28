using Class2_RazorSyntax.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class2_RazorSyntax.Controllers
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
         public IActionResult Datashare()
        {
            //----------------viewdata
            ViewData["name"] = "Warda Jawed";
            //----------------viewbag
            ViewBag.designation = "Faculty";
            //---------tempdata
            TempData["cnic"] = true;

            //-------------array
            string[] emp = { "Sara", "Ali", "Ahmed" };
            ViewBag.data = emp;
            return View();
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