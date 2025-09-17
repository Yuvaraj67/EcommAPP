using EcommAPP.Areas.Admin.Models;
using EcommAPP.Data;
using EcommAPP.Models;
using log4net.Repository.Hierarchy;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.IO;
using System.Linq;

namespace EcommAPP.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _logger;
        private readonly IWebHostEnvironment _WebHost;



        public ProductController(ApplicationDbContext logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _WebHost = webHostEnvironment;
        }
        public async Task<IActionResult> IndexAsync()
        {

            var products = await _logger.Products
                                     .Include(p => p.Category)
                                     .ToListAsync();
            return View(products);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_logger.Categories, "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product obj, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_WebHost.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }

                    obj.Image = uniqueFileName;
                }

                _logger.Products.Add(obj);
                await _logger.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            // reload dropdown if validation fails
            ViewBag.Categories = new SelectList(_logger.Categories, "Id", "CategoryName", obj.CategoryId);
            return View(obj);
        }




        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();

            }
            var product = _logger.Products
                          .Include(p => p.Category) // optional, if you want category info
                          .FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var product = _logger.Products.Find(id);
            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.Image))
            {
                var imagePath = Path.Combine(_WebHost.WebRootPath, "uploads", product.Image);
                if (System.IO.File.Exists(imagePath))
                    System.IO.File.Delete(imagePath);
                
            }
            _logger.Products.Remove(product);
            _logger.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();

            }
            var products = _logger.Products.Find(id);
            ViewBag.Categories = new SelectList(_logger.Categories, "Id", "CategoryName");
            ViewBag.Products = products;
            ViewBag.OldImage = products.Image;
            if (products == null)
            {
                return NotFound();
            }
            ViewBag.Categories = new SelectList(_logger.Categories, "Id", "CategoryName", products.CategoryId);

            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product product, IFormFile Image)
        {
            if (Image != null && Image.Length > 0)
            {
                string uploadsFolder = Path.Combine(_WebHost.WebRootPath, "uploads");
                string fileName = Guid.NewGuid().ToString() + "_" + Image.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Image.CopyToAsync(stream);
                }

                // Delete old image
                if (!string.IsNullOrEmpty(product.Image))
                {
                    string oldFile = Path.Combine(uploadsFolder, product.Image);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);
                }

                product.Image = fileName;
            }

            _logger.Update(product);
            await _logger.SaveChangesAsync();

            return RedirectToAction("Index");
        }




    }
}
