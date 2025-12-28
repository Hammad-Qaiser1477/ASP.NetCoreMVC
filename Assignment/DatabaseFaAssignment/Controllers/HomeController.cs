using DatabaseFaAssignment.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DatabaseFaAssignment.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DBFAContext context;

        public HomeController(ILogger<HomeController> logger, DBFAContext context)
        {
            _logger = logger;
            this.context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> ViewEmployee()
        {
            var employee = await context.Employees.ToListAsync();
            return View(employee);
        }

        public IActionResult AddEmployee()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult>AddEmployee(Employee emp)
        {
            if(ModelState.IsValid)
            {
                await context.Employees.AddAsync(emp);
                await context.SaveChangesAsync();
                TempData["insert_success"] = "Eployee Inserted Successfully";
                return RedirectToAction("ViewEmployee");
            }
            return View(emp);
        }

        [HttpGet]

        public async Task<IActionResult> EditEmployee(int? id)
        {
            if (id == null || context.Employees == null)
            {
                return NotFound();
            }
            var employee = await context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }


        [HttpPost]

        public async Task<IActionResult>EditEmployee(int id,Employee emp)
        {
            if(id != emp.Id)
            {
                return NotFound();
            }
            if(ModelState.IsValid)
            {
                context.Employees.Update(emp);
                await context.SaveChangesAsync();
                TempData["update_success"] = "Employee Updated Successfully";
                return RedirectToAction("ViewEmployee");
            }
            return View(emp);
        }
        [HttpGet]

        public async Task<IActionResult> DeleteEmployee(int id)
        {
            if(id == null || context.Employees == null)
            {
                return NotFound();
            }
            var employee = await context.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }
        [HttpPost]

        public async Task<IActionResult> DeleteEmployeeConfirmed(int id)
        {
            if (id == null || context.Employees == null)
            {
                return NotFound();
            }
            var employee = await context.Employees.FindAsync(id);
            if (employee != null)
            {
                context.Employees.Remove(employee);
                await context.SaveChangesAsync();
                TempData["delete_success"] = "Employee deleted Successfully";
                return RedirectToAction("ViewEmployee");
            }
            return View(employee);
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
