using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Shopping.Data;
using Shopping.Models;
using System.Globalization;
using System.Security.Cryptography;
using Product = Shopping.Models.Product;

namespace Shopping.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly shoppingContext db;
        public AdminController(ILogger<HomeController> logger,shoppingContext db)
        {
            _logger = logger;
            this.db = db;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string un,string pass)
        {
            try
            {
                if (un.Equals("admin") && pass.Equals("admin"))
                {
                    HttpContext.Session.SetString("username", un);// session variable create
                                                                  //TempData["sessionid"] = HttpContext.Session.Id;

                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.message = "Invalid Username and Password";

                }
            }
            catch (Exception ex)
            {
                ViewBag.message = ex.Message;

            }
            return View();
        }

        //--------------------------------------------Logout action
        public IActionResult Logout()
        {

            HttpContext.Session.Remove("username");

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Addcat()
        {

            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }
            return View();
        }

        [HttpPost]
        public IActionResult Addcat(Category cat)
        {
            if(cat!=null)
            {
                 db.Categories.Add(cat);
                  db.SaveChanges();
            }
            else
            {

            }
          
            return RedirectToAction("Showcat");
        }

        //------------------------show cat
        public IActionResult Showcat()
        {

            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }
            var cat_list = db.Categories.ToList();
            return View(cat_list);
        }
      
        //---------------------------del cat
        public IActionResult delcat(int id)
        {
            var delid = db.Categories.Find(id);
            db.Categories.Remove(delid);
            db.SaveChanges();
            return RedirectToAction("Showcat");
        }

        //-----------------------product work
        //------------add pro
        [HttpGet]
        public IActionResult Addpro()
        {

            //------------shows category list in product form
            var categories = db.Categories.ToList();          
            ViewBag.catdata = categories;


            //----------------------session work
            ViewBag.catdata = db.Categories.ToList();

            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }

            return View();
        }
          [HttpPost]
        public IActionResult Addpro(Models.Product pro ,IFormFile ProImg)
        {
            ViewBag.catdata = db.Categories.ToList();
            if (ModelState.IsValid)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upl_images");
                string imgpath=Path.Combine(folder, ProImg.FileName);

                if(!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                var stream = new FileStream(imgpath,FileMode.Create);

                ProImg.CopyTo(stream);

            }

            string? imgname = ProImg.FileName;
            pro.ProImg = imgname;

            //-------------------------now inserting data to db

            db.Entry(pro).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            db.SaveChanges();

            //----------------------session work
          

            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }

            return RedirectToAction("Showpro");
        }


        //------------show pro
        public IActionResult Showpro()
        {

            if (HttpContext.Session.GetString("username") == null)
            {
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.mysession = HttpContext.Session.GetString("username").ToString();
            }
            ViewBag.pro_list = db.ProDetails.ToList();
            return View();
           
        }


        //------------del pro
        public IActionResult delpro(int id)
        {
            
           var did=db.Products.Find(id);         
            db.Products.Remove(did);
            db.SaveChanges();

            return RedirectToAction("Showpro");
        }

        //------------update pro
        [HttpGet]
        public IActionResult uppro(int id)
        {
            ViewBag.catdata = db.Categories.ToList();
            var show = db.Products.FirstOrDefault(option => option.ProId == id);         
            return View(show);
          
        }


        [HttpPost]
        [HttpPost]
        public IActionResult uppro(Product up_pro, int id, IFormFile upimg)
        {
            ViewBag.catdata = db.Categories.ToList();
            var show = db.Products.Find(id);

            if (show != null)
            {
                show.ProName = up_pro.ProName;
                show.ProDesc = up_pro.ProDesc;
                show.ProPrice = up_pro.ProPrice;
                show.CatidFk = up_pro.CatidFk;

                // Handle the image upload
                if (upimg != null && upimg.Length > 0)
                {
                    // Define a path to store the image
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/upl_images", upimg.FileName);

                    // Save the file to the server
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        upimg.CopyTo(stream);
                    }

                    // Update the image path in the database (assuming ProImg is a string that stores the file path)
                    show.ProImg = "/" + upimg.FileName;
                }

                db.SaveChanges();
                return RedirectToAction("Showpro");
            }

            return NotFound();
        }

        //public IActionResult uppro(Product up_pro, int id)
        //{

        //    ViewBag.catdata = db.Categories.ToList();
        //    // var show = db.Products.FirstOrDefault(option => option.ProId == id);
        //    var show = db.Products.Find(id);
        //    show.ProName = up_pro.ProName;
        //    show.ProDesc = up_pro.ProDesc;
        //    show.ProPrice = up_pro.ProPrice;
        //    show.ProImg = up_pro.ProImg;
        //    show.CatidFk = up_pro.CatidFk;



        //    db.SaveChanges();
        //    return RedirectToAction("Showpro");
        //}

        //[HttpPost]
        //public IActionResult Pro_Edit(Product product, string upimg)
        //{
        //    if (upimg != null)
        //    {
        //        var up_product = new Product()
        //        {
        //            ProId = product.ProId,
        //            ProName = product.ProName,
        //            ProPrice = product.ProPrice,
        //            ProDesc = product.ProDesc,
        //            ProImg = upimg,
        //            CatidFk = product.CatidFk
        //        };
        //        db.Entry(up_product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //    }
        //    else
        //    {

        //    }


        //    db.SaveChanges();
        //    return RedirectToAction("Showpro");
        //}

    }
}
