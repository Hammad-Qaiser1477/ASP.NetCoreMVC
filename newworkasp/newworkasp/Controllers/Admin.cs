using Microsoft.AspNetCore.Mvc;
using newworkasp.Models;
using System.Diagnostics;

namespace newworkasp.Controllers
{
    public class Admin : Controller
    {
        private readonly ILogger<Admin> _logger;

        public Admin(ILogger<Admin> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AppointmentForm()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AppointmentForm(string pname,string pemail,string disease)
        {
            ViewBag.Pname = pname;
            ViewBag.Pemail = pemail;
            ViewBag.Disease = disease;
            return View("AppointmentDetails");
        }
        [HttpGet]
        public IActionResult DoctorForm()
        {
            return View();
        }
        [HttpPost]
        public IActionResult DoctorForm(Doctor doctor)
        {
            return View("DoctorDetails",doctor);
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