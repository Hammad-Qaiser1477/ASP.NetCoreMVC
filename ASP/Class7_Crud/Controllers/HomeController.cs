using Class7_Crud.Data;
using Class7_Crud.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Class7_Crud.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly crudContext db;
        public HomeController(ILogger<HomeController> logger,crudContext db)
        {
            this.db = db;
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.data=db.Students.ToList();
            return View();
        }
        public IActionResult UserRegister()
        {
           
            return View();
        }
        //------------------insert
        [HttpPost]
        public IActionResult UserRegister(Registeration r)
        {

           db.Registerations.Add(r);
           db.SaveChanges();
            ViewBag.msg = "Data Inserted";
            //---------------ye method user ko register karane k bad show krwa dega
            return RedirectToAction("ShowUser");
        }
     
        /// -------------read
      
        public IActionResult ShowUser()
        {
            ViewBag.showdata=db.Registerations.ToList();
            return View();
        } 
        
        //----------------delete
        public IActionResult deluser(int did)
        {
            var finduser = db.Registerations.Find(did);   
            db.Registerations.Remove(finduser);
            db.SaveChanges();
            return RedirectToAction("ShowUser"); 
        }
        //-------------------------update
        public IActionResult upduser(int uid)
        {
          var show = db.Registerations.FirstOrDefault(option=>option.RegId == uid);
            return View(show);
        }
        [HttpPost]
        public IActionResult upduser(int hideid,Registeration updata)
        {
            var olddata = db.Registerations.FirstOrDefault(option => option.RegId == hideid);
            olddata.RegName=updata.RegName;
            olddata.RegEmail=updata.RegEmail;
            olddata.RegPassword = updata.RegPassword;
            db.SaveChanges();
            return RedirectToAction("ShowUser");
        }

        //-----------------file upload work
         public IActionResult addfile()
        {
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