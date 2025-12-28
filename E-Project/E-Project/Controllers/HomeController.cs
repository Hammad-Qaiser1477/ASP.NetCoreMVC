using E_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace E_Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EcommContext db;
        IWebHostEnvironment env;

        public HomeController(ILogger<HomeController> logger, EcommContext db, IWebHostEnvironment env)
        {
            _logger = logger;
            this.db = db;
            this.env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(Register register)
        {
            if (ModelState.IsValid)
            {
                db.tbl_register.Add(register);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(Register reg)
        {
            var register = db.tbl_register.Where(row => row.Reg_Email == reg.Reg_Email && row.Reg_password == reg.Reg_password).FirstOrDefault();

            if (register != null)
            {
                HttpContext.Session.SetString("registeruserid", register.Reg_Id.ToString());
                HttpContext.Session.SetString("register_name", register.Reg_Name);

                return RedirectToAction("Index");

            }
            ViewBag.Error = "Incorrect Email or Password.";
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("registeruserid");
            HttpContext.Session.Remove("register_name");

            return RedirectToAction("Login");
        }
        public IActionResult AirLinePackage()
        {
            var packages = db.tbl_airlinePackages.Include(pkg => pkg.Airline).ToList();
            return View(packages);
        }

        [HttpPost]
        public IActionResult AirLinePackage(Register user)
        {

            if (HttpContext.Session.GetString("registeruserid") != null)
            {
                return RedirectToAction("Booking");
            }
            return RedirectToAction("Login");
        }


        public IActionResult Booking(int pid)
        {
            if (HttpContext.Session.GetString("registeruserid") != null)
            {
                ViewBag.pid = pid;
                ViewBag.flightlist = db.tbl_airlines.ToList();
                return View("Booking");
            }
            return RedirectToAction("Login");
        }

        //POST: UserDetails Form submission
       [HttpPost]
        public IActionResult Booking(Booking b)
        {
            db.tbl_booking.Add(b);
            db.SaveChanges();

            ViewBag.bookingId = b.Id;

            var airlinePackage = db.tbl_airlinePackages.Find(b.package_id);

            ViewBag.Price = airlinePackage.AirlinePrice;
            ViewBag.Dest = airlinePackage.AirlineDestination;

            return View("Payment");
        }

        [HttpPost]
        public IActionResult Payment(Payment p1)
        {
            db.tbl_payment.Add(p1);
            db.SaveChanges();

            return RedirectToAction("Index");


        }

        public IActionResult Flight()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult News()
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