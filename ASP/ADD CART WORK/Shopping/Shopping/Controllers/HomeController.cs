using Microsoft.AspNetCore.Mvc;
using Shopping.Data;
using Shopping.Models;
using System.Diagnostics;
using System.Security.Cryptography;

namespace Shopping.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly shoppingContext db;
        public HomeController(ILogger<HomeController> logger,shoppingContext db)
        {
            _logger = logger;
            this.db = db;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }


  //      public IActionResult Shop()
  //      {
		//	var cat_list = db.Categories.ToList();
		//	return View(cat_list);
		//}

       //--------------------cat
		public IActionResult Shop(string CatId)
		{
			ViewBag.cat = db.Categories.ToList();
			
			if (CatId == null)
			{
			
				ViewBag.pro= db.Products.ToList();
			}
			else
			{
				ViewBag.pro = db.Products.Where(a => a.CatidFk == Convert.ToInt32(CatId)).ToList();
                
			}

			return View();
			//return View();
		}


		public IActionResult singlepro(int id)
		{
            //ViewBag.pro = database.Products.Where(x => x.Proid == id).ToList();

            ViewBag.pro = db.ProDetails.Where(option => option.ProId == id).ToList();

			return View();
		}





		//===============Checkout work start=================
		
	
        
        [HttpGet]
		public IActionResult cart()
		{
            ViewBag.catdata=db.Categories.ToList();
            ViewBag.prodata=db.Products.ToList();
            ViewBag.c = ok.c;

			return View();
		}
        [HttpPost]
        public IActionResult cart(string pid ,string pqty)
        {
            ViewBag.catdata = db.Categories.ToList();
            ViewBag.prodata = db.Products.ToList();
            // Agar cart mein product ka ID mil jaye jo user ne diya hai, to uski quantity ko update karte hain.
            foreach (var item in ok.c)
            {
                if (item.id == Convert.ToInt32(pid))
                {
                    item.quantity += Convert.ToInt32(pqty);
                    ViewBag.c = ok.c;
                    return View();
                }
            }

            cart ca = new cart() { id = Convert.ToInt32(pid), quantity = Convert.ToInt32(pqty) };
            ok.c.Add(ca);
            ViewBag.c = ok.c;

            return View();
        }
        //----------------------empty cart

        public IActionResult RemoveFromCart(int productId)
        {

            var itemToRemove = ok.c.Single(r => r.id == productId);
            ok.c.Remove(itemToRemove);

            return RedirectToAction("cart");
        }

        public IActionResult Checkout()
        {
            ViewBag.catdata = db.Categories.ToList();
            ViewBag.prodata = db.Products.ToList();
            ViewBag.cart = ok.c;

            // Calculate total, tax, and grand total
            var total = ok.c.Sum(item => item.quantity * db.Products.FirstOrDefault(p => p.ProId == item.id).ProPrice);
            var tax = (total * 5) / 100;
            var grandTotal = total + tax;

            ViewBag.Total = total;
            ViewBag.Tax = tax;
            ViewBag.GrandTotal = grandTotal;

            return View();
        }


        [HttpPost]
        public IActionResult Checkout(string name, string email, string address, string phone,string city, int zipCode)
        {
            // Create new user
            var user = new User
            {
                Uname = name,
                Uemail = email,
                Uaddress = address,
                Uphone = phone,
                Ucity = city,
                Uzip = zipCode
            };
            db.Users.Add(user);
            db.SaveChanges();

            // Create new order
            var total = ok.c.Sum(item => item.quantity * db.Products.FirstOrDefault(p => p.ProId == item.id).ProPrice);
            var tax = (total * 5) / 100;
            var grandTotal = total + tax;

            var order = new Order
            {
                UserId = user.UserId,
                TotalAmount = total,
                Tax = tax,
                GrandTotal = grandTotal,
                
            };
            db.Orders.Add(order);
            db.SaveChanges();

            // Create order items
            foreach (var cartItem in ok.c)
            {
                var product = db.Products.FirstOrDefault(p => p.ProId == cartItem.id);
                var orderItem = new Orderdetail
                {
                    OrderIdFk = order.OrderId,
                    ProductIdFk = product.ProId,
                    Quantity =Convert.ToInt32(cartItem.quantity),
                    Price =Convert.ToDecimal(product.ProPrice)
                };
                db.Orderdetails.Add(orderItem);
            }
            db.SaveChanges();

            // Clear the cart after the order is placed
            ok.c.Clear();

            return RedirectToAction("OrderConfirmation");
        }


        public IActionResult OrderConfirmation()
        {
            return View();
        }  
        
        
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        public IActionResult Contact()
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