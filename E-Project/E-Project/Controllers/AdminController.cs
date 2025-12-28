using E_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;  // Required for session management
using System.IO;
using System.Linq;
using System;

namespace E_Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly EcommContext db;
        IWebHostEnvironment env;
        public AdminController(EcommContext db, IWebHostEnvironment env)
        {
            this.db = db;
            this.env = env;
        }
        public IActionResult Index()


        {
    
            if (HttpContext.Session.GetString("adminusername") != null)
            {
                return View();
            }

            return RedirectToAction("Login");
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(Admin adminForm)
        {
            var adminData = db.tbl_admin.Where(row => row.admin_email == adminForm.admin_email && row.admin_password == adminForm.admin_password).SingleOrDefault();

            if (adminData != null)
            {
                HttpContext.Session.SetString("adminuserid", adminData.admin_id.ToString());
                HttpContext.Session.SetString("adminusername", adminData.admin_name);
                HttpContext.Session.SetString("adminimage", adminData.admin_image);
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Incorrect Email or Password";

            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("adminuserid");
            HttpContext.Session.Remove("adminusername");
            HttpContext.Session.Remove("adminimage");

            return RedirectToAction("Login");
        }
        public IActionResult Profile()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {

                int id = int.Parse(HttpContext.Session.GetString("adminuserid"));

                var admin = db.tbl_admin.Find(id);

                AdminViewModel admin1 = new AdminViewModel
                {
                    admin_id = admin.admin_id,
                    admin_name = admin.admin_name,
                    admin_email = admin.admin_email,
                    admin_password = admin.admin_password,
                };
                ViewBag.admin_img = admin.admin_image;

                return View(admin1);

            }

            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Profile(AdminViewModel admin1)
        {
            int id = int.Parse(HttpContext.Session.GetString("adminuserid"));
            var admin = db.tbl_admin.Find(id);

            if (ModelState.IsValid)
            {
                string fileName = admin.admin_image;

                if (admin.admin_image != null)
                {
                    string folderPath = Path.Combine(env.WebRootPath, "images", "admin");
                    fileName = Guid.NewGuid().ToString() + "_" + admin1.admin_image.FileName;
                    string fullPath = Path.Combine(folderPath, fileName);
                    admin1.admin_image.CopyTo(new FileStream(fullPath, FileMode.Create));
                }

                admin.admin_name = admin1.admin_name;
                admin.admin_email = admin1.admin_email;
                admin.admin_password = admin1.admin_password;
                admin.admin_image = fileName;

                HttpContext.Session.SetString("adminimage", fileName);

                db.tbl_admin.Update(admin);
                db.SaveChanges();
            }
            ViewBag.admin_image = admin.admin_image;
            return RedirectToAction("Index");
        }


        public IActionResult AddAirline()
        {
            if (HttpContext.Session.GetString("adminusername") != null)
            {
                return View();
            }

            return RedirectToAction("Login");


            
        }

        [HttpPost]
        public IActionResult AddAirline(airline a)
        {
            db.tbl_airlines.Add(a);
            db.SaveChanges();
            return RedirectToAction("ViewAirline");


        }


        public IActionResult ViewAirline()
        {
            if (HttpContext.Session.GetString("adminusername") != null)
            {

            var viewAirlines= db.tbl_airlines.ToList();
            return View(viewAirlines);
            
            }

            return RedirectToAction("Login");

        }


        public IActionResult DeleteAirline(int? airline_id)
        {
            var findairline = db.tbl_airlines.Find(airline_id);

            db.tbl_airlines.Remove(findairline);
            db.SaveChanges();

            return RedirectToAction("ViewAirline");
        }


        public IActionResult AddPackage()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                ViewBag.airlineData = db.tbl_airlines.ToList();

                return View();
            }
            return RedirectToAction("Login");
        }


        [HttpPost]
        public IActionResult AddPackage(airlinepackage_view a1)
        {

            if (HttpContext.Session.GetString("adminusername") != null)
            {
                if(ModelState.IsValid)
                {
                    var fileName = "";

                    if (a1.AirlineImage!=null)
                    {
                        string folderPath = Path.Combine(env.WebRootPath, "AssetsAdmin", "images");
                        fileName = Guid.NewGuid().ToString() + "_" + a1.AirlineImage.FileName;
                        string fullPath = Path.Combine(folderPath, fileName);
                        a1.AirlineImage.CopyTo(new FileStream(fullPath, FileMode.Create));
                    }

                    AirlinePackages a2 = new AirlinePackages
                    {
                        AirlineDestination = a1.AirlineDestination,
                        AirlineTime = a1.AirlineTime,  
                        AirlineDate=a1.AirlineDate,
                        AirlineId = a1.AirlineId,
                       AirlinePrice=a1.AirlinePrice,
                        AirlineImage = fileName
                    };

                    db.tbl_airlinePackages.Add(a2);
                    db.SaveChanges();
                    return RedirectToAction("ViewPackages");

                }


            }

            return RedirectToAction("Login");

        }




        public IActionResult ViewPackages()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                var showPackage = db.tbl_airlinePackages.ToList();
                return View(showPackage);
            }
            return RedirectToAction("Login");
        }


        public IActionResult DeletePackage(int package_id)
        {
            var del_pack_id = db.tbl_airlinePackages.Find(package_id);
             db.tbl_airlinePackages.Remove(del_pack_id);
            db.SaveChanges();
            return RedirectToAction("ViewPackages");
        }


        public IActionResult AddFlights()
        {
            if (HttpContext.Session.GetString("adminusername") != null)
            {
                return View();
            }
            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult AddFlights(FlightViewModel f1)
        {

            if (HttpContext.Session.GetString("adminusername") != null)
            {
                if (ModelState.IsValid)
                {
                    var FileName = "";

                    if (f1.Flight_Image != null)
                    {
                        string folderPath = Path.Combine(env.WebRootPath, "AssetsAdmin", "images");
                        FileName = Guid.NewGuid().ToString() + "_" + f1.Flight_Image.FileName;
                        string fullPath = Path.Combine(folderPath, FileName);
                        f1.Flight_Image.CopyTo(new FileStream(fullPath, FileMode.Create));
                    }

                    Flight f2 = new Flight
                    {
                        Flight_Name = f1.Flight_Name,
                        Flight_To_Time = f1.Flight_To_Time,
                        Flight_To_Dest = f1.Flight_To_Dest,
                        Flight_From_Time = f1.Flight_From_Time,
                        Flight_From_Dest = f1.Flight_From_Dest,
                        Flight_Price = f1.Flight_Price,
                        Flight_Image = FileName
                    };

                    db.tbl_flights.Add(f2);
                    db.SaveChanges();
                    return RedirectToAction("ViewFlights");

                }

            }
            return RedirectToAction("Login");

        }
        public IActionResult ViewFlights()
        {
            // Database se flights fetch karna
            var showflight = db.tbl_flights.ToList();  // Assuming tbl_flights is your table name

            // Agar flights nahi milti, toh ek message set karenge
            if (showflight == null || !showflight.Any())
            {
                ViewBag.Message = "No flights available at the moment.";
            }

            return View(showflight);  // Flights ko View me pass karenge
        }



        public IActionResult DeleteFlight(int? Flight_Id)
        {
            var del_Flig_id = db.tbl_flights.Find(Flight_Id);
            if (del_Flig_id != null)
            {
                db.tbl_flights.Remove(del_Flig_id);
                db.SaveChanges();
            }
            return RedirectToAction("ViewFlights");
        }
        //===========================================================
        public IActionResult BookingDetail()
        {
            if (HttpContext.Session.GetString("adminusername") != null)
            {

                var viewBooking = db.tbl_booking.ToList();
                return View(viewBooking);

            }

            return RedirectToAction("Login");

        }
        //public IActionResult DeleteBooking(int? Id)
        //{
        //    if (Id == null)
        //    {
        //        return NotFound();
        //    }

        //    var del_book_id = db.tbl_booking.Find(Id);
        //    if (del_book_id == null)
        //    {
        //        return NotFound();
        //    }

        //    db.tbl_booking.Remove(del_book_id);
        //    db.SaveChanges();
        //    return RedirectToAction("BookingDetail");
        //}




        public IActionResult Payment()
        {
            if (HttpContext.Session.GetString("adminusername") != null)
            {

                var viewPayment = db.tbl_payment.ToList();
                return View(viewPayment);

            }

            return RedirectToAction("Login");

        }


    }
}
