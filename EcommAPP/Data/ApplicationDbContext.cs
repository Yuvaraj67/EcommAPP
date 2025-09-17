using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using EcommAPP.Areas.Admin.Models;
using EcommAPP.Areas.Customer.Models;

namespace EcommAPP.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

      

        public DbSet<Cart> Carts { get; set; }

        public DbSet<Order> Orders { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Electronics", Displaynum = "1" },
                new Category { Id = 2, CategoryName = "Furniture", Displaynum = "2" },
                new Category { Id = 3, CategoryName = "Food & Kitchen", Displaynum = "3" },
                new Category { Id = 4, CategoryName = "Hospital & Beauty", Displaynum = "4" },
                new Category { Id = 5, CategoryName = "Clothes & Wear", Displaynum = "5" },
                new Category { Id = 6, CategoryName = "Books & More", Displaynum = "6" },
                new Category { Id = 7, CategoryName = "Sports", Displaynum = "7" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, ProductName = "Laptop", Description = "High-performance laptop", Price = 999, CategoryId=1,Image="adsshfg" },
                new Product { Id = 2, ProductName = "Sofa", Description = "Comfortable 3-seater sofa", Price = 499, CategoryId = 2,Image = "adsshfg" },
                new Product { Id = 3, ProductName = "Blender", Description = "Multi-speed kitchen blender", Price = 79 , CategoryId = 3, Image = "sfanna" },
                new Product { Id = 4, ProductName = "Shampoo", Description = "Herbal anti-dandruff shampoo", Price = 12 , CategoryId = 4, Image = "thybbg" },
                new Product { Id = 5, ProductName = "T-Shirt", Description = "100% cotton t-shirt", Price = 19 , CategoryId = 5, Image = "adsshfg" },
                new Product { Id = 6, ProductName = "Novel", Description = "Bestselling fiction novel", Price = 14, CategoryId = 6, Image = "mnrd" },
                new Product { Id = 7, ProductName = "Football", Description = "Professional size football", Price = 29, CategoryId = 7 , Image = "adsshfg" },
                new Product { Id = 8, ProductName = "Headphones", Description = "Noise-cancelling headphones", Price = 199 , CategoryId = 1 , Image = "adsshfg" },
                new Product { Id = 9, ProductName = "Dining Table", Description = "Wooden dining table for 6", Price = 799, CategoryId = 2 , Image = "adsshfg" },
                new Product { Id = 10, ProductName = "Microwave", Description = "800W microwave oven", Price = 89, CategoryId =1 , Image = "adsshfg" }  
            );

            _ = modelBuilder.Entity<Cart>().HasData(
                new Cart { Id = 1, ProductId = 2, Quantity = 1 },
                new Cart { Id = 2, ProductId = 3, Quantity = 1 });

            _ = modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, CustomerName = "John Doe", TotalAmount = 578, Status = "Pending", OrderDate = new DateTime(2025,6,20) },
                new Order { OrderId = 2, CustomerName = "Jane Smith", TotalAmount = 199, Status = "Completed", OrderDate=new DateTime(2024, 5, 7) }
            );
        }

    }
    }
