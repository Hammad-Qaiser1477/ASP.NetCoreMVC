using CrudApp.Data;
using CrudApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CrudApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly crudContext db;

        public HomeController(ILogger<HomeController> logger, crudContext db)
        {
            this.db = db;
            _logger = logger;
        }

        public IActionResult Index()
        {
            //---------------show
            ViewBag.list=db.Students.ToList();
            return View();
        }
        public IActionResult RegisterUser()
        {          
            return View();
        }
        [HttpPost]
        public IActionResult RegisterUser(Register reg)
        {          
            //-----------add data
            db.Registers.Add(reg);
            db.SaveChanges();
            return RedirectToAction("ShowUser");
        }

        public IActionResult ShowUser()
        {
            ViewBag.data=db.Registers.ToList();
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