using Class3_Models.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class3_Models.Controllers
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
                new Student{id=101,name="Sara",age=23,batch="2309c1",gender="Female"},
                new Student{id=102,name="Ali",age=23,batch="2309c1",gender="male"},
                new Student{id=103,name="Sana",age=23,batch="2309c1",gender="Female"},
                new Student{id=104,name="Marium",age=23,batch="2309c1",gender="Female"},
                new Student{id=105,name="Saba",age=23,batch="2309c1",gender="Female"},
                new Student{id=106,name="Daniya",age=23,batch="2309c1",gender="Female"}
            };
            ViewBag.data=std;   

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