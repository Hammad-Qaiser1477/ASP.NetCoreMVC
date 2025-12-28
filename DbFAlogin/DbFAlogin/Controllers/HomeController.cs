using DbFAlogin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Diagnostics;

namespace DbFAlogin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EcommContext _commContext;
        IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, EcommContext commContext,IWebHostEnvironment env)
        {
            _logger = logger;
            _commContext = commContext;
            _env = env;
        }

        public IActionResult Index()
        {
            if(HttpContext.Session.GetString("username")!=null)
            {
                ViewBag.Username=HttpContext.Session.GetString("username");
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }
        public IActionResult Logout()
        {
            if (HttpContext.Session.GetString("username")!=null)
            {
                HttpContext.Session.Remove("username");
            }
            return RedirectToAction("Login");
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(UserViewModel user)
        {
            if(ModelState.IsValid)
            {
                //1) Store image in folder
                string fileName = "";
                if(user.UserImage != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "images");
                    fileName = Guid.NewGuid().ToString() + "_" + user.UserImage.FileName;

                    string fullPath = Path.Combine(folderPath, fileName);
                    user.UserImage.CopyTo(new FileStream(fullPath, FileMode.Create));
                }
                //2) convert user VM into user

                User u2 = new User
                {
                    UserName = user.UserName,
                    UserEmail = user.UserEmail,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserPassword = user.UserPassword,
                    UserImage = fileName,
                };

                //3 store User In VM


                _commContext.Users.Add(u2);
                _commContext.SaveChanges();
                TempData["register_success"] = "User Account Created";
                return RedirectToAction("Login");
            }
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(User formdata)
        {
            var user =_commContext.Users.Where(row => row.UserEmail == formdata.UserEmail && row.UserPassword == formdata.UserPassword).FirstOrDefault();
            
            if(user != null) 
            {
                HttpContext.Session.SetString("username", user.UserName);
                HttpContext.Session.SetString("userimage", user.UserImage);
                return RedirectToAction("Index");
            }
            ViewBag.Loginfailed = "Incorrect User Email or Password";
            return View();
        }

        public IActionResult Privacy()
        {
            if(HttpContext.Session.GetString("username")!=null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login");
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}