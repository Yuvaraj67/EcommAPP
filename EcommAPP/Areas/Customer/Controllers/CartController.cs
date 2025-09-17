using EcommAPP.Data;
using EcommAPP.Areas.Customer.Models;
using EcommAPP.Areas.Admin.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommAPP.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Show cart items
        public IActionResult Index()
        {
            var cartItems = _db.Carts
                               .Include(c => c.Product) // Include product details
                               .ToList();
            return View(cartItems);
        }

        // Add product to cart
        public IActionResult AddToCart(int id)
        {
            var product = _db.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            // check if product already in cart
            var cartItem = _db.Carts.FirstOrDefault(c => c.ProductId == id);
            if (cartItem != null)
            {
                cartItem.Quantity += 1; // increase quantity
            }
            else
            {
                var newCartItem = new Cart
                {
                    ProductId = product.Id,
                    Quantity = 1
                };
                _db.Carts.Add(newCartItem);
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Remove item from cart
        public IActionResult Delete(int id)
        {
            var cartItem = _db.Carts.Find(id);
            if (cartItem != null)
            {
                _db.Carts.Remove(cartItem);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
