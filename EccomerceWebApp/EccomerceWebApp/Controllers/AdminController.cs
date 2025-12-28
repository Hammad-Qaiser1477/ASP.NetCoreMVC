using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using EccomerceWebApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceWebApp.Controllers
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
            if (HttpContext.Session.GetString("adminuserid") != null)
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
            var adminData = db.tbl_admin.Where(row => row.Admin_Email == adminForm.Admin_Email && row.Admin_Password == adminForm.Admin_Password).SingleOrDefault();

            if (adminData != null)
            {
                HttpContext.Session.SetString("adminuserid", adminData.Admin_Id.ToString());
                HttpContext.Session.SetString("adminusername", adminData.Admin_Name);
                HttpContext.Session.SetString("adminimage", adminData.Admin_Image);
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
                //Work

                int id = int.Parse(HttpContext.Session.GetString("adminuserid"));

                var admin = db.tbl_admin.Find(id);

                AdminViewModel admin1 = new AdminViewModel
                {
                    Admin_Id = admin.Admin_Id,
                    Admin_Name = admin.Admin_Name,
                    Admin_Email = admin.Admin_Email,
                    Admin_Password = admin.Admin_Password,
                };

                ViewBag.admin_image = admin.Admin_Image;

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


                string fileName = admin.Admin_Image;

                if (admin1.Admin_Image != null)
                {
                    string folderPath = Path.Combine(env.WebRootPath, "images", "admin");
                    fileName = Guid.NewGuid().ToString() + "_" + admin1.Admin_Image.FileName;
                    string fullPath = Path.Combine(folderPath, fileName);

                    admin1.Admin_Image.CopyTo(new FileStream(fullPath, FileMode.Create));

                }

                admin.Admin_Name = admin1.Admin_Name;
                admin.Admin_Email = admin1.Admin_Email;
                admin.Admin_Password = admin1.Admin_Password;
                admin.Admin_Image = fileName;


                db.tbl_admin.Update(admin);
                db.SaveChanges();

            }

            ViewBag.admin_image = admin.Admin_Image;

            return View();

        }
        public IActionResult AddCategory()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                return View();
            }
            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult AddCategory(Category c1)
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                if (ModelState.IsValid)
                {
                    db.tbl_category.Add(c1);
                    db.SaveChanges();
                    return RedirectToAction("ViewCategories");
                }
                return View();
            }
            return RedirectToAction("Login");
        }
        public IActionResult ViewCategories()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                var categories = db.tbl_category.ToList();
                return View(categories);
            }
            return RedirectToAction("Login");
        }
        public IActionResult AddProduct()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                var categoriesDB = db.tbl_category.ToList();

                var categoriesSL = new List<SelectListItem>();

                foreach (var category in categoriesDB)
                {
                    categoriesSL.Add(
                        new SelectListItem
                        {
                            Text = category.CategoryName,
                            Value = category.Id.ToString()
                        }
                    );
                }

                ViewBag.categoriesSL = categoriesSL;


                return View();
            }
            return RedirectToAction("Login");
        }
        [HttpPost]
        public IActionResult AddProduct(ProductViewModel p1)
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                if (ModelState.IsValid)
                {
                    string Filename = "";
                    if (p1.ProductImage != null)
                    {
                        string foldername = Path.Combine(env.WebRootPath, "images", "products");
                        Filename = Guid.NewGuid().ToString() + "_" + p1.ProductImage.FileName;
                        string fullPath = Path.Combine(foldername, Filename);

                        p1.ProductImage.CopyTo(new FileStream(fullPath, FileMode.Create));
                    }
                    Product p2 = new Product
                    {
                        ProductName = p1.ProductName,
                        ProductPrice = p1.ProductPrice,
                        ProductDescription = p1.ProductDescription,
                        Product_CatId = p1.Product_CatId,
                        ProductImage = Filename,
                    };
                    db.tbl_product.Add(p2);
                    db.SaveChanges();
                    return RedirectToAction("ViewProducts");
                }
                return View();
            }

            return RedirectToAction("Login");
        }
        public IActionResult ViewProducts()
        {
            if (HttpContext.Session.GetString("adminuserid") != null)
            {
                var products = db.tbl_product.Include(p => p.Category).ToList();
                return View(products);
            }

            return RedirectToAction("Login");
        }




    }
}
