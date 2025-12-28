
using Asp.Net_Assignment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;

namespace Asp.Net_Assignment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;
        IWebHostEnvironment _env;

        public HomeController(ILogger<HomeController> logger, AppDbContext context, IWebHostEnvironment env)
        {
            _logger = logger;
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(ProductViewModel product)
        {
            if (ModelState.IsValid)
            {
                //1) Store image in folder
                string fileName = "";
                if (product.ProductImage != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "images");
                    fileName = Guid.NewGuid().ToString() + "_" + product.ProductImage.FileName;

                    string fullPath = Path.Combine(folderPath, fileName);
                    product.ProductImage.CopyTo(new FileStream(fullPath, FileMode.Create));
                }
                //2) convert user VM into user
                Product p2 = new Product
                {
                    ProductTitle = product.ProductTitle,
                    ProductPrice = product.ProductPrice,
                    ProductImage = fileName,
                };
                //3 store User In VM


                _context.tbl_products.Add(p2);
                _context.SaveChanges();
                return RedirectToAction("ViewProduct");
            }
            return View();
        }
        public IActionResult ViewProduct()
        {
            var products = _context.tbl_products.ToList();
            return View(products);
        }

        public IActionResult EditProduct(int? id)
        {
            var product = _context.tbl_products.Find(id);
            ProductViewModel pro1 = new ProductViewModel
            {
                ProductId = product.ProductId,
                ProductTitle = product.ProductTitle,
                ProductPrice = product.ProductPrice,
            };
            ViewBag.product_image = product.ProductImage;

            return View(pro1);
        }
        [HttpPost]

        public IActionResult EditProduct(ProductViewModel pro1, int? id)
        {
            
            var product = _context.tbl_products.Find(id);
            if (ModelState.IsValid)
            {
                string fileName = product.ProductImage;

                if (pro1.ProductImage != null)
                {
                    string folderPath = Path.Combine(_env.WebRootPath, "images");
                    fileName = Guid.NewGuid().ToString() + "_" + pro1.ProductImage.FileName;
                    string fullPath = Path.Combine(folderPath, fileName);

                    pro1.ProductImage.CopyTo(new FileStream(fullPath, FileMode.Create));

                }
                product.ProductTitle = pro1.ProductTitle;
                product.ProductPrice = pro1.ProductPrice;
                product.ProductImage = fileName;

                _context.tbl_products.Update(product);
                _context.SaveChanges();
                return RedirectToAction("ViewProduct");
            }
            ViewBag.product_image = product.ProductImage;
            return View();
        }
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.tbl_products.Find(id);
            if (product != null)
            {
                _context.tbl_products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("ViewProduct");
        }



    }
}
