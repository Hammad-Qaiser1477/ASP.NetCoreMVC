using Class3Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class3Models.Controllers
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
            var std = new List<Student>
            {
                new Student { Id=101,Name="Hammad",Age=22,Batch="2309C1",Gender="Male"},
                new Student { Id=102,Name="Khalid",Age=24,Batch="2309C1",Gender="Male"},
                new Student { Id=103,Name="Huma",Age=23,Batch="2309C1",Gender="Female"},
                new Student { Id=104,Name="Haseeb",Age=22,Batch="2309C1",Gender="Male"},
                new Student { Id=105,Name="Hafsa",Age=27,Batch="2309C1",Gender="Female"},
                new Student { Id=106,Name="Hashim",Age=22,Batch="2309C1",Gender="Male"},
                new Student { Id=107,Name="Hiba",Age=28,Batch="2309C1",Gender="Female"},
                new Student { Id=108,Name="Hania",Age=22,Batch="2309C1",Gender="Female"},
                new Student { Id=109,Name="Hameed",Age=32,Batch="2309C1",Gender="Male"},
                new Student { Id=110,Name="Hamza",Age=22,Batch="2309C1",Gender="Male"},
            };
            ViewBag.Stddata = std;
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