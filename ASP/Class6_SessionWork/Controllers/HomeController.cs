using Class6_SessionWork.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class6_SessionWork.Controllers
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
        [HttpPost]
        public IActionResult Index(string uname,string upass)
        {
            if(uname.Equals("warda") && upass.Equals("123"))
            {
                //-------------------session set karana he
                HttpContext.Session.SetString("username", uname);
                //------------------agr new view pe send krna he tw
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.msg = "Invalid Crediential";
            }
            return View();
        }

        public IActionResult Dashboard()
        {
            //----------session get krna h tw
            ViewBag.user=HttpContext.Session.GetString("username");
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