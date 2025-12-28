using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TestCodeFA.Models;

namespace TestCodeFA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            this.db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult>ViewBooks()
        {
            var books = await db.Books.ToListAsync();
            return View(books);
        }
        [HttpGet]

        public IActionResult CreateBooks() 
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>CreateBooks( Book bk)
        {
            if(ModelState.IsValid) 
            {
                await db.Books.AddAsync(bk);
                await db.SaveChangesAsync();
                return RedirectToAction("ViewBooks");
            }
            return View(bk);
        }
        [HttpGet]
        public async Task<IActionResult> EditBooks(int? id)
        {
            if (id == null || db.Books == null)
            {
                return NotFound();
            }
            var books = await db.Books.FindAsync(id);
            if (books == null)
            {
                return NotFound();
            }
            return View(books);
        }

        [HttpPost]

        public async Task<IActionResult> EditBooks(int? id, Book bk)
        {
            if (id != bk.BookId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                db.Books.Update(bk);
                await db.SaveChangesAsync();
                return RedirectToAction("ViewBooks");
            }
            return View(bk);
        }
        [HttpGet]
        public async Task<IActionResult> DeleteBooks(int? id)
        {
            if (id == null || db.Books == null)
            {
                return NotFound();
            }
            var books = await db.Books.FindAsync(id);
            if (books == null)
            {
                return NotFound();
            }
            return View(books);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteBooksConfirmed(int? id)
        {
            if (id == null || db.Books == null)
            {
                return NotFound();
            }
            var books = await db.Books.FindAsync(id);
            if (books != null)
            {
                db.Books.Remove(books);
                await db.SaveChangesAsync();
            }
            return RedirectToAction("ViewBooks");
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