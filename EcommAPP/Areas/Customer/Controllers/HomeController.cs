using System.Diagnostics;
using EcommAPP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcommAPP.Data;

namespace EcommAPP.Areas.Customer.Controllers
{ 

    [Area ("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // Add a DbContext to access the database

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            
            _context = context; // Initialize the DbContext
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products // Use the DbContext to access the Products table
                                     .Include(p => p.Category)
                                     .ToListAsync();
            return View(products); // Pass the products to the view 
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
