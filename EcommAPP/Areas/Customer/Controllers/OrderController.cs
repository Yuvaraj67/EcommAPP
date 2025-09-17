using EcommAPP.Areas.Customer.Models;
using EcommAPP.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommAPP.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Step 1: Show Place Order Page
        public IActionResult Index()
        {
            var cart = _context.Carts
                .Include(c => c.Product) // load related products
                .ToList();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            double total = cart
                .Where(c => c.Product != null)
                .Sum(c => (double)c.Product.Price * c.Quantity);

            Order order = new Order
            {
                CustomerName = User.Identity?.Name ?? "Guest",
                TotalAmount = total,
                Status = "Pending",
                CartItems = cart
            };

            return View(order);
        }

        // Step 2: Save Order
        [HttpPost]
        public IActionResult Index(Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderDate = DateTime.Now;
                order.Status = "Pending";
                order.CartItems = _context.Carts.ToList();

                _context.Orders.Add(order);
                _context.SaveChanges();

                return RedirectToAction("Payment", new { id = order.OrderId });
            }
            return View(order);
        }

        // Step 3: Payment Page
        public IActionResult Payment(int id)
        {
            var order = _context.Orders
                        .Where(o => o.OrderId == id)
                        .FirstOrDefault();

            if (order == null) return NotFound();

            return View(order);
        }
    }
}
