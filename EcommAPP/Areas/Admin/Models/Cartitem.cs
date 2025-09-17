using EcommAPP.Areas.Admin.Models;

namespace EcommAPP.Areas.Admin.Models

{
    public class Cartitem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }  // Foreign Key
        public Product? Product { get; set; } // Navigation Property
        public int Quantity { get; set; }

        public double TotalPrice => Product != null ? Product.Price * Quantity : 0;
    }
}

